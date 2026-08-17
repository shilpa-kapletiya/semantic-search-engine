
namespace SemanticSearchPoC.Models.DistilBert;

using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.OnnxRuntime.Tensors;
using Microsoft.ML.Transforms.Onnx;
using TorchSharp;

using static DilbertConstants;

public class DistilBert
{
    private static readonly string[] OutputColumnNames = [OutputColumnName];

    private static readonly string[] InputColumnNames = [InputIdsColumnName, AttentionMaskColumnName]; //, TokenTypeIdsColumnName];

    private readonly DistilBertConfig config;
    
    private readonly BertTokenizer tokenizer;
    
    private ConcurrentBag<OnnxScoringEstimator> queryPipeline;
    
    private const string OnnxModelFile = "../../../Onnx/msmarco-distilbert-dot-v5.onnx";
    private const string VocabularyFile = "../../../Vocabularies/bert_vocab.txt";

    public DistilBert(DistilBertConfig config)
    {
        this.config = config;
        this.tokenizer = new BertTokenizer(File.ReadAllLines(VocabularyFile).ToList());
        this.queryPipeline = [];
    }

    public torch.Tensor GenerateVectors(List<string> inputText)
    {
        var batchSize = inputText.Count;
        var encodedRecipeCorpus = this.PrepareInput(inputText);

        var mlContext = new MLContext();
        var pipeline = mlContext.Transforms.ApplyOnnxModel(OutputColumnNames, InputColumnNames, OnnxModelFile, GetInputShape(batchSize), null, true);
        
        return GenerateVectors(mlContext, GetSchemaDefinition(batchSize), batchSize, encodedRecipeCorpus, pipeline);
    }
    
    public torch.Tensor GenerateVectors(string queryText)
    {
        const int batchSize = 1;
        var encodedQueryText = this.PrepareInput(queryText);
        
        var mlContext = new MLContext();
        
        // optimize pipeline so next search does not have to apply onnx model
        if (queryPipeline.IsEmpty)
        {
            queryPipeline.Add(mlContext.Transforms.ApplyOnnxModel(OutputColumnNames, InputColumnNames, OnnxModelFile, GetInputShape(batchSize), null, true));
        }
        
        return GenerateVectors(mlContext, GetSchemaDefinition(batchSize), batchSize, encodedQueryText, queryPipeline.ToArray().First());
    }

    private torch.Tensor GenerateVectors(MLContext mlContext, SchemaDefinition inputSchema, int batchSize, DistilBertInput modelInput, OnnxScoringEstimator pipeline)
    {
        // Setup the onnx model
        var trainingData = mlContext.Data.LoadFromEnumerable(new List<DistilBertInput>(), inputSchema);
        
        var transformer = pipeline.Fit(trainingData);

        var outputSchema = GetOutputSchemaDefinition(batchSize);
        
        var engine = mlContext.Model.CreatePredictionEngine<DistilBertInput, DistilBertOutput>(transformer, inputSchemaDefinition: inputSchema, outputSchemaDefinition: outputSchema);
        
        var predict = engine.Predict(modelInput);
        
        return Pooling.MeanPooling(predict.Embedding, modelInput.AttentionMask, batchSize, this.config.MaxSequenceLength);
    }

    /// <summary>
    /// Output schema dimensions: batchSize x sequence x 768
    /// </summary>
    /// <param name="batchSize">Batch Size</param>
    /// <returns>instance of <see cref="SchemaDefinition"/></returns>
    private SchemaDefinition GetOutputSchemaDefinition(int batchSize)
    {
        var outputSchema = SchemaDefinition.Create(typeof(DistilBertOutput));
        outputSchema[OutputColumnName].ColumnType = new VectorDataViewType(NumberDataViewType.Single, batchSize, this.config.MaxSequenceLength, 768);
        
        return outputSchema;
    }

    /// <summary>
    /// Get input schema. Onnx models do not support variable dimension vectors.
    /// We're using schema definitions to predict a batch. Input schema dimensions: batchSize x sequence
    /// </summary>
    /// <param name="batchSize">Batch Size</param>
    /// <returns>instance of <see cref="SchemaDefinition"/></returns>
    private SchemaDefinition GetSchemaDefinition(int batchSize)
    {
        var inputSchema = SchemaDefinition.Create(typeof(DistilBertInput));
        inputSchema[InputIdsColumnName].ColumnType = new VectorDataViewType(NumberDataViewType.Int64, batchSize, this.config.MaxSequenceLength);
        inputSchema[AttentionMaskColumnName].ColumnType = new VectorDataViewType(NumberDataViewType.Int64, batchSize, this.config.MaxSequenceLength);
       // inputSchema[TokenTypeIdsColumnName].ColumnType = new VectorDataViewType(NumberDataViewType.Int64, batchSize, this.config.MaxSequenceLength);
        
        return inputSchema;
    }
    
    /// <summary>
    /// Onnx models may have hardcoded dimensions for inputs.
    /// Use a custom schema for variable dimension since the number of
    /// text documents are a user input for us (batchSize).
    /// </summary>
    /// <param name="batchSize">Batch Size</param>
    private Dictionary<string, int[]> GetInputShape(int batchSize)
    {
        // Onnx models may have hardcoded dimensions for inputs. Use a custom
        // schema for variable dimension since the number of text documents
        // are a user input for us (batchSize).
        return new Dictionary<string, int[]>
        {
            { InputIdsColumnName, [batchSize, this.config.MaxSequenceLength] },
            { AttentionMaskColumnName, [batchSize, this.config.MaxSequenceLength] }
          //  { TokenTypeIdsColumnName, [batchSize, this.config.MaxSequenceLength] }
        };
    }

    private DistilBertInput PrepareInput(string text)
    {
        return Encode(this.tokenizer.Tokenize(new[] { text }), this.config.MaxSequenceLength);
    }
    
    private DistilBertInput PrepareInput(IEnumerable<string> texts)
    {
        var inputTexts = texts.ToList();
        var batchSize = inputTexts.Count;
        
        var distilBertInputs = inputTexts
           .Select(text => Encode(this.tokenizer.Tokenize(new[] { text }), this.config.MaxSequenceLength))
           .ToList();
        
        // Convert encoded inputs to tensors
        var inputIdsTensor = new DenseTensor<long>(distilBertInputs.SelectMany(i => i.InputIds).ToArray(), new[] { batchSize, this.config.MaxSequenceLength });
        var attentionMaskTensor = new DenseTensor<long>(distilBertInputs.SelectMany(i => i.InputIds).ToArray(), new[] { batchSize, this.config.MaxSequenceLength });
        //var tokenTypeIdsTensor = new DenseTensor<long>(distilBertInputs.SelectMany(i =>i.TokenTypeIds).ToArray(), new[] { batchSize, this.config.MaxSequenceLength });
        
        return new DistilBertInput
        {
            InputIds = inputIdsTensor.ToArray(),
            AttentionMask = attentionMaskTensor.ToArray(),
           // TokenTypeIds = tokenTypeIdsTensor.ToArray()
        };
    }

    private static DistilBertInput Encode(List<(string Token, int Index)> tokens, int maxSequenceLength)
    {
        var padding = Enumerable
            .Repeat(0L, maxSequenceLength - tokens.Count)
            .ToList();

        var tokenIndexes = tokens
            .Select(token => (long)token.Index)
            .Concat(padding)
            .ToArray();

        var inputMask =
            tokens.Select(o => 1L)
                .Concat(padding)
                .ToArray();
        
        // var segmentIndexes = GetSegmentIndexes(tokens)
        //     .Concat(padding)
        //     .ToArray();

        return new DistilBertInput
        {
            InputIds = tokenIndexes,
            AttentionMask = inputMask,
           // TokenTypeIds = segmentIndexes
        };
    }
    
    // private static List<long> GetSegmentIndexes(List<(string Token, int Index)> tokens)
    // {
    //     var segmentIndex = 0;
    //     var segmentIndexes = new List<long>();
    //
    //     foreach (var (token, _) in tokens)
    //     {
    //         segmentIndexes.Add(segmentIndex);
    //         
    //         if (token == DefaultTokens.Separation)
    //         {
    //             segmentIndex++;
    //         }
    //     }
    //
    //     return segmentIndexes;
    // }
}