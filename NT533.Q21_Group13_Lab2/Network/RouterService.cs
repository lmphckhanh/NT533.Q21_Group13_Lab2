using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Identify; // Đổi sang Identify hoặc Auth tùy project bạn
using NT533.Q21_Group13_Lab2.HttpHelper;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class RouterService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/routers";

        public class RouterResponse
        {
            public List<RouterItem> routers { get; set; }
            public RouterItem router { get; set; }
        }

        public class RouterItem
        {
            public string id { get; set; }
            public string name { get; set; }
            public bool admin_state_up { get; set; } // Chuyển sang bool cho khớp JSON
            public string status { get; set; }
            public ExternalGatewayInfo external_gateway_info { get; set; }
        }

        public class ExternalGatewayInfo
        {
            public string network_id { get; set; }
        }

        // 1. Lấy danh sách Router
        public async Task<(bool success, string content, string newToken)> GetRouterAsync(string token, string username, string password, string id = null)
        {
            string currentToken = token;
            string url = string.IsNullOrEmpty(id) ? URL : $"{URL}/{id}";

            for (int i = 0; i < 3; i++) // Retry 3 lần
            {
                var response = await http.GetAsync(url, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực (Unauthorized)", currentToken);
                }

                string content = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, content, currentToken);
            }
            return (false, "Retry thất bại sau nhiều lần thử", currentToken);
        }

        // 2. Tạo Router mới
public async Task<(bool success, string message, string content, string newToken)> PostRouterAsync(string token, string username, string password, string name, bool adminStateUp, string networkId)
        {
            string currentToken = token;
            var body = new
            {
                router = new
                {
                    name = name,
                    admin_state_up = adminStateUp,
                    external_gateway_info = string.IsNullOrEmpty(networkId) ? null : new { network_id = networkId }
                }
            };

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

                string content = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, response.ReasonPhrase, content, currentToken);
            }
            return (false, "Retry tạo Router thất bại", "", currentToken);
        }

        // 2b. Thêm interface cho Router
        public async Task<(bool success, string message, string content, string newToken)> AddRouterInterfaceAsync(
            string token, string username, string password, string routerId, string subnetId)
        {
            string currentToken = token;
            string url = $"{URL}/{routerId}/add_router_interface";
            var body = new { subnet_id = subnetId };
            string json = JsonConvert.SerializeObject(body);

            for (int i = 0; i < 3; i++)
            {
                var response = await http.PutAsync(url, json, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", "", currentToken);
                }

                string content = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, response.ReasonPhrase, content, currentToken);
            }

            return (false, "Retry thêm interface Router thất bại", "", currentToken);
        }

        // 3. Xóa Router (Hỗ trợ xóa hàng loạt)
        public async Task<(bool success, string message, string newToken)> DeleteRouterAsync(string token, string username, string password, List<string> routerIds)
        {
            string currentToken = token;

            foreach (var id in routerIds)
            {
                bool isDeleted = false;
                for (int i = 0; i < 3; i++)
                {
                    var response = await http.DeleteAsync($"{URL}/{id}", currentToken);

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        var tokenRes = await new TokenService().GetTokenAsync(username, password);
                        if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                        return (false, $"Lỗi xác thực khi xóa {id}", currentToken);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        isDeleted = true;
                        break;
                    }
                }

                if (!isDeleted)
                    return (false, $"Xóa Router ID {id} thất bại", currentToken);
            }

            return (true, "Xóa thành công", currentToken);
        }
    }
}