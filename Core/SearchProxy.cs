using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Core;

namespace Core;

public class SearchProxy : ISearchLogic
{
    private string serverEndPoint = "/api/search/";

    private HttpClient mHttp;

    public SearchProxy(HttpClient http)
    {
        mHttp = http;
    }

    public async Task<SearchResult> Search(string[] query, int maxAmount)
    {
        var completeUrl = $"{serverEndPoint}{String.Join(",", query)}/{maxAmount}";
        return await mHttp.GetFromJsonAsync<SearchResult>(completeUrl);
    }
}