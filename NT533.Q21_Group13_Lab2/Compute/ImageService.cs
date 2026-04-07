using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Compute
{
    internal class ImageService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-image.uitiot.vn/v2/images";
        public class ImageResponse
        {
            public List<Image> images { get; set; }
        }

        public class Image
        {
            public string id { get; set; }
            public string name { get; set; }
            public string status { get; set; }
            public int min_ram { get; set; }
            public int min_disk { get; set; }
            public string visibility { get; set; }

            [Newtonsoft.Json.JsonProperty("protected")]
            public bool is_protected { get; set; }
            public string checksum { get; set; }
            public long size { get; set; }
            public string disk_format { get; set; }
            public string container_format { get; set; }
            public string owner { get; set; }
            public string description { get; set; }
            public DateTime updated_at { get; set; }
        }

        public async Task<(bool, string)> GetImageAsync(string token, string username, string password)
        {
            // Kiểm tra đầu vào thay vì gọi Main._username
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return (false, "Username hoặc Password đang null");
            }

            int maxRetry = 5;
            string lastError = "";

            for (int i = 0; i < maxRetry; i++)
            {
                var response = await http.GetAsync(URL, token);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    TokenService tokenService = new TokenService();
                    // Sử dụng username/password được truyền vào từ Form Main
                    var tokenResponse = await tokenService.GetTokenAsync(username, password);

                    if (tokenResponse.Item1)
                    {
                        token = tokenResponse.Item2;
                        // Sau khi lấy token mới, thử lại ngay
                        continue;
                    }
                    else
                    {
                        lastError = "Không lấy được token mới";
                        break;
                    }
                }

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return (true, content);
                }

                return (false, response.ReasonPhrase);
            }

            return (false, string.IsNullOrEmpty(lastError) ? "Retry thất bại sau 5 lần" : lastError);
        }
    }
}
