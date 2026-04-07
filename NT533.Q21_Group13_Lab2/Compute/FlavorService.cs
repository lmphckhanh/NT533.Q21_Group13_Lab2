using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Identify; // Đảm bảo đúng namespace của TokenService
using NT533.Q21_Group13_Lab2.HttpHelper;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Compute
{
    internal class FlavorService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        // Sử dụng /flavors/detail để lấy đầy đủ RAM, Disk, VCPUs
        private const string URL = "https://cloud-compute.uitiot.vn/v2.1/flavors/detail";

        public class FlavorResponse
        {
            public List<FlavorItem> flavors { get; set; }
        }

        public class FlavorItem
        {
            public string id { get; set; }
            public string name { get; set; }
            public int ram { get; set; }
            public int vcpus { get; set; }
            public int disk { get; set; }
            public string swap { get; set; }
        }

        public async Task<(bool, string)> GetFlavorAsync(string token, string username, string password)
        {
            string currentToken = token;

            // Thử tối đa 3 lần nếu gặp lỗi Unauthorized
            for (int i = 0; i < 3; i++)
            {
                var response = await http.GetAsync(URL, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    // Gọi TokenService để lấy token mới
                    TokenService tokenService = new TokenService();
                    var tokenRes = await tokenService.GetTokenAsync(username, password);

                    if (tokenRes.Item1)
                    {
                        currentToken = tokenRes.Item2;
                        continue; // Thử lại với token mới
                    }
                    else
                    {
                        return (false, "Lấy token mới thất bại.");
                    }
                }

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return (true, content);
                }

                return (false, "Lỗi API: " + response.ReasonPhrase);
            }

            return (false, "Retry quá số lần cho phép.");
        }
    }
}