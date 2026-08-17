namespace SemanticSearchPoC.Models.DistilBert;

public class DistilBertConfig
{
    public DistilBertConfig()
    {
        this.MaxSequenceLength = 256;
    }

    public int MaxSequenceLength { get;}
}