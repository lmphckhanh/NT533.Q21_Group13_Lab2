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
    }
}
