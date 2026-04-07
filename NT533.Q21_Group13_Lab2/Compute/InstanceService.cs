using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Compute
{
    internal class InstanceService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-compute.uitiot.vn/v2.1/servers";
        private const string DETAIL_URL = "https://cloud-compute.uitiot.vn/v2.1/servers/detail";

        public class InstanceResponse
        {
            public List<Server> servers { get; set; }
            public Server server { get; set; }
        }

        public class Server
        {
            [JsonProperty("id")]
            public string id { get; set; }
            
            public string name { get; set; }
            public string status { get; set; }
            [JsonProperty("image_id")]
            public string image { get; set; }
            [JsonProperty("flavor_id")]
            public string flavor { get; set; }
            public string user_id { get; set; }
            public string tenant_id { get; set; }
            public string created { get; set; }
            public string updated { get; set; }
            public Dictionary<string, object> metadata { get; set; }
            public Dictionary<string, List<IPInfo>> addresses { get; set; }
            [JsonProperty("key_name")]
            public string key_name { get; set; }

            public Server()
            {
                metadata = new Dictionary<string, object>();
                addresses = new Dictionary<string, List<IPInfo>>();
            }

            public class IPInfo
            {
                public int version { get; set; }
                public string addr { get; set; }

                [Newtonsoft.Json.JsonProperty("OS-EXT-IPS:type")]
                public string type { get; set; }

                [Newtonsoft.Json.JsonProperty("OS-EXT-IPS-MAC:mac_addr")]
                public string mac_addr { get; set; }
            }
        }

        // 1. Liệt kê Instance
        public async Task<(bool success, string content, string newToken)> GetInstanceAsync(string token, string username, string password)
        {
            string currentToken = token;
            for (int i = 0; i < 3; i++)
            {
                var response = await http.GetAsync(DETAIL_URL, currentToken);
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

        // 2. Tạo Instance mới
        public async Task<(bool success, string message, string content, string newToken)> PostInstanceAsync(
            string token, 
            string username, 
            string password, 
            string name, 
            string imageId, 
            string flavorId,
            string networkId = null,
            Dictionary<string, string> metadata = null)
        {
            string currentToken = token;
            
            var serverData = new
            {
                name = name,
                imageRef = imageId,
                flavorRef = flavorId,
                metadata = metadata ?? new Dictionary<string, string>()
            };

            // Thêm network nếu có
            if (!string.IsNullOrEmpty(networkId))
            {
                var bodyWithNetwork = new
                {
                    server = new
                    {
                        name = name,
                        imageRef = imageId,
                        flavorRef = flavorId,
                        networks = new[] { new { uuid = networkId } },
                        metadata = metadata ?? new Dictionary<string, string>()
                    }
                };
                return await PostInstanceInternalAsync(currentToken, username, password, JsonConvert.SerializeObject(bodyWithNetwork));
            }
            else
            {
                var body = new { server = serverData };
                return await PostInstanceInternalAsync(currentToken, username, password, JsonConvert.SerializeObject(body));
            }
        }

        private async Task<(bool success, string message, string content, string newToken)> PostInstanceInternalAsync(
            string token, 
            string username, 
            string password, 
            string json)
        {
            string currentToken = token;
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

        // 3. Xóa Instance
        public async Task<(bool success, string message, string newToken)> DeleteInstanceAsync(
            string token, 
            string username, 
            string password, 
            string instanceId)
        {
            string currentToken = token;
            string deleteUrl = $"{URL}/{instanceId}";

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

        // 4. Tạo Instance từ Boot Volume (Volume-backed)
        public async Task<(bool success, string message, string content, string newToken)> CreateInstanceFromBootVolumeAsync(
            string token,
            string username,
            string password,
            string name,
            string flavorId,
            string bootVolumeId,
            string networkId = null,
            Dictionary<string, string> metadata = null)
        {
            string currentToken = token;

            // Block device mapping cho boot volume
            var blockDeviceMapping = new object[]
            {
                new
                {
                    boot_index = 0,
                    delete_on_termination = false,
                    destination_type = "volume",
                    source_type = "volume",
                    uuid = bootVolumeId
                }
            };

            object body;

            if (!string.IsNullOrEmpty(networkId))
            {
                body = new
                {
                    server = new
                    {
                        name = name,
                        flavorRef = flavorId,
                        block_device_mapping_v2 = blockDeviceMapping,
                        networks = new[] { new { uuid = networkId } },
                        metadata = metadata ?? new Dictionary<string, string>()
                    }
                };
            }
            else
            {
                body = new
                {
                    server = new
                    {
                        name = name,
                        flavorRef = flavorId,
                        block_device_mapping_v2 = blockDeviceMapping,
                        metadata = metadata ?? new Dictionary<string, string>()
                    }
                };
            }

            string json = JsonConvert.SerializeObject(body);
            return await PostInstanceInternalAsync(currentToken, username, password, json);
        }

        public async Task<(bool success, string message, string content, string newToken)> CreateWebInstanceFromBootVolumeAsync(
            string token,
            string username,
            string password,
            string name,
            string flavorId,
            string bootVolumeId,
            string networkId,
            string securityGroupName,
            string userData,
            Dictionary<string, string> metadata = null)
        {
            string currentToken = token;

            var blockDeviceMapping = new object[]
            {
                new
                {
                    boot_index = 0,
                    delete_on_termination = false,
                    destination_type = "volume",
                    source_type = "volume",
                    uuid = bootVolumeId
                }
            };

            var body = new
            {
                server = new
                {
                    name = name,
                    flavorRef = flavorId,
                    block_device_mapping_v2 = blockDeviceMapping,
                    networks = new[] { new { uuid = networkId } },
                    security_groups = string.IsNullOrEmpty(securityGroupName) ? null : new[] { new { name = securityGroupName } },
                    user_data = string.IsNullOrEmpty(userData) ? null : Convert.ToBase64String(Encoding.UTF8.GetBytes(userData)),
                    metadata = metadata ?? new Dictionary<string, string>()
                }
            };

            string json = JsonConvert.SerializeObject(body);
            return await PostInstanceInternalAsync(currentToken, username, password, json);
        }

        // 5. Lấy thông tin Instance chi tiết
        public async Task<(bool success, string content, string newToken)> GetInstanceDetailAsync(
            string token, 
            string username, 
            string password, 
            string instanceId)
        {
            string currentToken = token;
            string detailUrl = $"{URL}/{instanceId}";
            
            for (int i = 0; i < 3; i++)
            {
                var response = await http.GetAsync(detailUrl, currentToken);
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
