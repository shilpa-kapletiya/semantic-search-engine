namespace SemanticSearchPoC.Models.DistilBert;

using Microsoft.ML.Data;

using static DilbertConstants;

public class DistilBertInput
{
    // See https://huggingface.co/transformers/model_doc/distilbert.html
    
    // Dimensions: batch, sequence
    [VectorType(1, 256)]
    [ColumnName(InputIdsColumnName)]
    public long[] InputIds { get; set; }

    // Dimensions: batch, sequence
    [VectorType(1, 256)]
    [ColumnName(AttentionMaskColumnName)]
    public long[] AttentionMask { get; set; }
   
    // Bert only 
    
    // // Dimensions: batch, sequence
    // [VectorType(1, 256)]
    // [ColumnName(TokenTypeIdsColumnName)]
    // public long[] TokenTypeIds { get; set; }
}
