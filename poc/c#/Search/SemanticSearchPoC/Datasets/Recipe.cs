namespace SemanticSearchPoC.Datasets;

using CsvHelper.Configuration.Attributes;

public class Recipe
{
    [Index(1)]
    public string RecipeName { get; set; }

    [Index(2)]
    public string Rating { get; set; }

    [Index(4)]
    public string Course { get; set; }

    [Index(5)]
    public string Cuisine { get; set; }
        
    [Index(6)]
    public string Ingredients { get; set; }
}