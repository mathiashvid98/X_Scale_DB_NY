using System;
using System.Threading.Tasks;
using Core;
using StackExchange.Redis;
using System.Text.Json;

namespace SearchAPI.Logic
{
    public class SearchLogicCached
    {
        private readonly SearchLogic _searchLogic;
        private readonly Core.IDatabase _database;
        private readonly IConnectionMultiplexer _redis;

        public SearchLogicCached(Core.IDatabase database)
        {
            _database = database;
            _searchLogic = new SearchLogic(database);
            
            var redisConnectionString = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING") ?? "localhost";
            _redis = ConnectionMultiplexer.Connect(redisConnectionString);
        }

        public async Task<SearchResult> Search(string[] query, int maxAmount)
        {
            StackExchange.Redis.IDatabase db = _redis.GetDatabase();
            string cacheKey = $"search:{string.Join(",", query)}:{maxAmount}";

            // Try to get from cache
            var cachedResult = await db.StringGetAsync(cacheKey);
            if (!cachedResult.IsNullOrEmpty)
            {
                var result = JsonSerializer.Deserialize<SearchResult>(cachedResult);
                result.Ignored.Add("Served from Redis Cache"); // Indication for demo purposes
                return result;
            }

            // If not in cache, perform search
            var searchResult = await _searchLogic.Search(query, maxAmount);

            // Save to cache (expire after 10 minutes)
            string jsonResult = JsonSerializer.Serialize(searchResult);
            await db.StringSetAsync(cacheKey, jsonResult, TimeSpan.FromMinutes(10));

            return searchResult;
        }
    }
}
