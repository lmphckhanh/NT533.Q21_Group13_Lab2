using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class SubnetService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/subnets";

        public class SubnetResponse
        {
            public List<SubnetItem> subnets { get; set; }
            public SubnetItem subnet { get; set; }
        }

        public class SubnetItem
        {
            public string id { get; set; }
            public string name { get; set; }
            public string gateway_ip { get; set; }
            public string cidr { get; set; }
            public int ip_version { get; set; } // OpenStack thường dùng kiểu int (4 hoặc 6)
            public string network_id { get; set; }
        }

        // 1. Lấy danh sách Subnet
        public async Task<(bool success, string content, string newToken)> GetSubnetAsync(string token, string username, string password, string id = null)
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
                    return (false, "Lỗi xác thực Token", currentToken);
                }

                if (response.IsSuccessStatusCode)
                    return (true, await response.Content.ReadAsStringAsync(), currentToken);

                return (false, response.ReasonPhrase, currentToken);
            }
            return (false, "Hết lượt thử (Retry)", currentToken);
        }

        // 2. Tạo Subnet mới
        public async Task<(bool success, string content, string newToken)> PostSubnetAsync(string token, string username, string password,
            string name, string cidr, string networkid, string ipversion, string gateway)
        {
            string currentToken = token;

            // Chuẩn bị Body JSON bằng ExpandoObject (Dynamic)
            dynamic subnetData = new ExpandoObject();
            subnetData.name = name;
            subnetData.network_id = networkid;
            subnetData.ip_version = int.Parse(ipversion);
            subnetData.cidr = cidr;

            if (!string.IsNullOrWhiteSpace(gateway))
            {
                subnetData.gateway_ip = gateway;
            }

            var body = new { subnet = subnetData };
            string json = JsonConvert.SerializeObject(body);

            for (int i = 0; i < 3; i++)
            {
                var response = await http.PostAsync(URL, json, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực Token", currentToken);
                }

                if (response.IsSuccessStatusCode)
                    return (true, await response.Content.ReadAsStringAsync(), currentToken);

                return (false, await response.Content.ReadAsStringAsync(), currentToken);
            }
            return (false, "Retry thất bại", currentToken);
        }

        // 3. Xóa Subnet (Hỗ trợ xóa mảng IDs)
        public async Task<(bool success, string message, string newToken)> DeleteSubnetAsync(string token, string username, string password, string[] subids)
        {
            string currentToken = token;
            foreach (var subid in subids)
            {
                string url = $"{URL}/{subid}";
                var response = await http.DeleteAsync(url, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; /* Retry delete logic can be added here */ }
                }

                if (!response.IsSuccessStatusCode)
                    return (false, $"Lỗi khi xóa Subnet {subid}: {response.ReasonPhrase}", currentToken);
            }
            return (true, "Xóa thành công", currentToken);
        }
    }
}