using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class PortService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/ports";

        public class PortResponse
        {
            public List<Port> ports { get; set; }
        }
        public class Port
        {
            public string id { get; set; }
            public string network_id { get; set; }
            public List<FixedIP> fixed_ips { get; set; }
            public string device_owner { get; set; }
        }

        public class FixedIP
        {
            public string ip_address { get; set; }
            public string subnet_id { get; set; }
        }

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

        public async Task<(List<Port>, string token)> GetPorts(string token, string username, string password, string instanceId = null)
        {
            try
            {
                string currentToken = token;
                string url = $"https://cloud-network.uitiot.vn/v2.0/ports";
                if (instanceId != null)
                {
                    url = $"https://cloud-network.uitiot.vn/v2.0/ports?device_id={instanceId}";
                }

                for (int i = 0; i < 3; i++)
                {
                    var response = await http.GetAsync(url, currentToken);

                    if (response.StatusCode == HttpStatusCode.Unauthorized)
                    {
                        var tokenRes = await new TokenService().GetTokenAsync(username, password);
                        if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                        return (null, currentToken);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        string json = await response.Content.ReadAsStringAsync();
                        var portResponse = JsonConvert.DeserializeObject<PortResponse>(json);
                        return (portResponse?.ports, currentToken);
                    }
                        

                    return (null, currentToken);
                }

                return (null, currentToken);

                //HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, url);

                //// 🔑 Token OpenStack
                //request.Headers.Add("X-Auth-Token", token);

                //HttpResponseMessage response = await _httpClient.SendAsync(request);

                //if (!response.IsSuccessStatusCode)
                //    return null;

                //string json = await response.Content.ReadAsStringAsync();

                //var portResponse = JsonConvert.DeserializeObject<PortResponse>(json);

                //return portResponse?.ports;
            }
            catch
            {
                return (null,token);
            }
        }
    }
}
