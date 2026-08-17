namespace SemanticSearchPoC.Models.DistilBert;

using Microsoft.ML.Data;

using static DilbertConstants;

public class DistilBertOutput
{
    // See https://huggingface.co/transformers/model_doc/distilbert.html
    
    // Dimensions: batch, sequence, hidden_size
    [VectorType(1, 256, 768)]
    [ColumnName(OutputColumnName)]
    public float[] Embedding { get; set; }
}