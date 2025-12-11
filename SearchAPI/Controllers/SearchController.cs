using System.Threading.Tasks;
using Core;
using Microsoft.AspNetCore.Mvc;
using SearchAPI.Logic;

namespace SearchAPI.Controllers;

[ApiController]
[Route("api")]
public class SearchController : ControllerBase
{
    
    [HttpGet]
    [Route("search/{query}/{maxAmount}")]
    public async Task<SearchResult> Search(string query, int maxAmount)
    {
        var mDatabase = new DatabasePostgres();
        var logic = new SearchLogicCached(mDatabase);
        var result = await logic.Search(query.Split(","), maxAmount);
        result.Host = Environment.GetEnvironmentVariable("HOSTNAME");
        return result;
    }

    [HttpGet]
    [Route("ping")]
    public string? Ping()
    {
        return Environment.GetEnvironmentVariable("HOSTNAME");
    }
    
}
