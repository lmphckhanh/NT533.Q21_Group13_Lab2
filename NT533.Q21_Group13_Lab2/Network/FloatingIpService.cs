using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Net;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class FloatingIpService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/floatingips";

        public class FloatingIPResponse
        {
            public List<FloatingIP> floatingips { get; set; }
            public FloatingIP floatingip { get; set; }
        }

        public class FloatingIP
        {
            public string id { get; set; }
            public string floating_ip_address { get; set; }
            public string description { get; set; }
            public string dns_name { get; set; }
            public string dns_domain { get; set; }
            public string fixed_ip_address { get; set; }
            public string floating_network_id { get; set; }
            public string status { get; set; }
            public string port_id { get; set; }
            public PortDetails port_details { get; set; }
        }
        public class PortDetails
        {
            public string device_id { get; set; }
        }

        public async Task<(bool success, string message, string content, string newToken)> CreateAndAssociateFloatingIpAsync(
            string token, string username, string password, string floatingNetworkId, string portId)
        {
            string currentToken = token;
            var body = new
            {
                floatingip = new
                {
                    floating_network_id = floatingNetworkId,
                    port_id = portId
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

            return (false, "Retry tạo Floating IP thất bại", "", currentToken);
        }

        public async Task<(bool, string, string)> GetFloatingIPAsync(string token, string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return (false, "Username hoặc Password đang null", token);
            }

            int maxRetry = 5;
            string currentToken = token;

            for (int i = 0; i < maxRetry; i++)
            {
                var response = await http.GetAsync(URL, token);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", currentToken);
                }

                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    return (true, content,currentToken);
                }

                return (false, response.ReasonPhrase,currentToken);
            }

            return (false, "Retry thất bại sau 5 lần", currentToken);
        }
    }
}
