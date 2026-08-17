namespace SemanticSearchPoC;

using CsvHelper;
using SemanticSearchPoC.Datasets;
using SemanticSearchPoC.Models;
using SemanticSearchPoC.Models.DistilBert;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;

internal class Program
{
    private const string RecipeFile = "../../../Datasets/recipes_5000.csv";
    private const int LimitResults = 5;
        
    private static void Main()
    {
        Console.WriteLine("---------------");
        Console.WriteLine("Start Indexing");
        Console.WriteLine("---------------");

        var sw = Stopwatch.StartNew();

        var recipes = GetRecipes();

        var recipesForIndexing = recipes.Select(r => $"{r.RecipeName} {r.Course} {r.Cuisine} {r.Ingredients}").ToList();
        
        var model = new DistilBert(new DistilBertConfig());
        
        var recipeCorpusEmbeddings = model.GenerateVectors(recipesForIndexing);
        
        // TODO: persist corpus embeddings to vector database

        sw.Stop();
        Console.WriteLine($"\nFinished indexing. Time taken {sw.Elapsed.TotalSeconds} seconds\n");
        
        Console.WriteLine("---------------");
        Console.WriteLine("Start Searching");
        Console.WriteLine("---------------");
        
        do
        {
            Console.Write("\nEnter the recipe search query text or q to quit: ");
                
            var queryText = Console.ReadLine();

            if (queryText is null || queryText.Equals("q", StringComparison.InvariantCultureIgnoreCase))
            {
                break;
            }
            
            sw.Restart();
                
            var queryTextEmbeddings = model.GenerateVectors(queryText);
            
            // TODO: fetch corpusEmbeddings from vector database 
            
            var (tensorValues, tensorIndexes) = Similarity.TopKByCosineSimilarity(recipeCorpusEmbeddings, queryTextEmbeddings, LimitResults);
            
            // TODO: apply re-ranking algorithm

            var searchScores = tensorValues.data<float>().GetEnumerator();
            var searchIndexes = tensorIndexes.data<long>().ToList();
            
            DisplaySearchResults(searchIndexes, searchScores, recipes);
            
            sw.Stop();
            Console.WriteLine($"Search time taken: {sw.Elapsed.TotalMilliseconds} ms\n");

        } while (true);
        
        Console.WriteLine("\nFinished semantic search");
    }

    private static List<Recipe> GetRecipes()
    {
        using var reader = new StreamReader(RecipeFile);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        
        // TODO: limit to top 200 records during testing to speed up index process
        var recipes = csv.GetRecords<Recipe>().Take(200).ToList();
        return recipes;
    }

    private static void DisplaySearchResults(List<long> searchIndexes, IEnumerator<float> searchScores, List<Recipe> recipes)
    {
        Console.WriteLine();
        
        foreach (var searchIndex in searchIndexes)
        {
            searchScores.MoveNext();
            var index = (int)searchIndex;
            Console.WriteLine($"Recipe: {recipes[index].RecipeName}");
            Console.WriteLine($"Course: {recipes[index].Course}");
            Console.WriteLine($"Cuisine: {recipes[index].Cuisine}");
            Console.WriteLine($"Ingredient: {recipes[index].Ingredients}");
            Console.WriteLine($"Rating: {recipes[index].Rating}");
            Console.WriteLine($"Search Score: {searchScores.Current * 100}\n");
        }
    }
}