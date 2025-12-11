using System;
using Microsoft.AspNetCore.Mvc;

namespace LoadBalancer.Controllers
{
    [ApiController]
    [Route("api/search")]
    public class LoadBalancerController : ControllerBase
    {
        private static readonly string[] _servers = {
                                             "http://localhost:5154/api/search",
                                             "http://localhost:5155/api/search" };

        private static int next = 0;

        private static Object mLock = new();

        [HttpGet]
        [Route("{query}/{maxAmount}")]
        public void Get(string query, int maxAmount)
        {
            string server = "";
            lock (mLock)
            {
                server = $"{_servers[next]}/{query}/{maxAmount}";
                next = (next + 1) % _servers.Length;
            }
            Response.Redirect(server);
        }

        [HttpGet]
        [Route("ping")]
        public string? Ping()
        {
            return "LoadBalancer";
        }
    }
}

