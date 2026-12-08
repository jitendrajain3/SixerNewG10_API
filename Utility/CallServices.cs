using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace BigBossClone.Utility
{
    public class CallServices
    {
        private static readonly HttpClient SharedClient = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };

        public async static Task<string> GetResponce(string url)
        {
            var response = await SharedClient.GetStringAsync(new Uri(url));
            return response;
        }
    }
}
