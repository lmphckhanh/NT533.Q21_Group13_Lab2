using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Identify;
using NT533.Q21_Group13_Lab2.HttpHelper;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class NetworkService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/networks";

        public class NetworkResponse
        {
            public List<NetworkItem> networks { get; set; }
            public NetworkItem network { get; set; }
        }

        public class NetworkItem
        {
            public string id { get; set; }
            public string name { get; set; }
            public bool admin_state_up { get; set; }
            public string status { get; set; }
            public List<string> subnets { get; set; }
            public bool shared { get; set; }
            [JsonProperty("router:external")]
            public bool external { get; set; }
        }

        // 1. Liệt kê Network (Đã ok)
        public async Task<(bool success, string content, string newToken)> GetNetworkAsync(string token, string username, string password)
        {
            string currentToken = token;
            for (int i = 0; i < 3; i++)
            {
                var response = await http.GetAsync(URL, currentToken);
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", currentToken);
                }
                if (response.IsSuccessStatusCode)
                    return (true, await response.Content.ReadAsStringAsync(), currentToken);

                return (false, await response.Content.ReadAsStringAsync(), currentToken);
            }
            return (false, "Retry thất bại", currentToken);
        }

        public async Task<(bool success, string content, string newToken)> GetNetworkAsync(string token, string username, string password, string netid)
        {
            string url = URL;
            if (netid != null) url += "/" + netid;

            string currentToken = token;
            for (int i = 0; i < 3; i++)
            {
                var response = await http.GetAsync(url, currentToken);
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", currentToken);
                }
                if (response.IsSuccessStatusCode)
                    return (true, await response.Content.ReadAsStringAsync(), currentToken);

                return (false, await response.Content.ReadAsStringAsync(), currentToken);
            }
            return (false, "Retry thất bại", currentToken);
        }

        // 2. Tạo Network mới (Cập nhật để trả về content chứa ID)
        public async Task<(bool success, string message, string content, string newToken)> PostNetworkAsync(string token, string username, string password, string name, bool adminStateUp)
        {
            string currentToken = token;
            var body = new { network = new { name = name, admin_state_up = adminStateUp } };
            string json = JsonConvert.SerializeObject(body);

            for (int i = 0; i < 3; i++)
            {
                var response = await http.PostAsync(URL, json, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", "", currentToken);
                }

                string resContent = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, response.ReasonPhrase, resContent, currentToken);
            }
            return (false, "Retry thất bại", "", currentToken);
        }

        // 3. Xóa Network (Cập nhật thêm cơ chế Retry Token)
        public async Task<(bool success, string message, string newToken)> DeleteNetworkAsync(string token, string username, string password, string netId)
        {
            string currentToken = token;
            string deleteUrl = $"{URL}/{netId}";

            for (int i = 0; i < 3; i++)
            {
                var response = await http.DeleteAsync(deleteUrl, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", currentToken);
                }

                return (response.IsSuccessStatusCode, response.ReasonPhrase, currentToken);
            }
            return (false, "Retry thất bại", currentToken);
        }

        internal async Task DeleteNetworkAsync(string token, string? id)
        {
            throw new NotImplementedException();
        }
    }
}