using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Net;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class PortService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/ports";

        public async Task<(bool success, string content, string newToken)> GetPortsByDeviceIdAsync(
            string token, string username, string password, string deviceId)
        {
            string currentToken = token;
            string url = $"{URL}?device_id={deviceId}";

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
    }
}
