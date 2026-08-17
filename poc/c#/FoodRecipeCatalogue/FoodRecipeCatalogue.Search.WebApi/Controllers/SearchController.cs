using FoodRecipeCatalogue.Search.WebApi.Infrastructure;
using FoodRecipeCatalogue.Search.WebApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoodRecipeCatalogue.Search.WebApi.Controllers;

[ApiController]
[Route(ApiRoute.Search)]
public class SearchController : ControllerBase
{
    private readonly ILogger<SearchController> _logger;

    public SearchController(ILogger<SearchController> logger)
    {
        _logger = logger;
    }
    
    /// <summary>
    /// Search for recipes based on the query text provided. Will perform a semantic search on the food recipes catalogue.
    /// </summary>
    /// <param name="query">Query text to search</param>
    /// <returns>Return list of recipes</returns>
    [HttpGet]
    public async Task<ActionResult<List<RecipeModel>>> Get(string query)
    {
        // TODO: invoke semantic search api here
        
        return this.Ok(new List<RecipeModel>{new ()
        {
            Title = "Samosa"
        }});
    }
}