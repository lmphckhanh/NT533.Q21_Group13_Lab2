using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Storage
{
    internal class VolumeService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-volume.uitiot.vn/v3/volumes";

        public class VolumeResponse
        {
            public List<Volume> volumes { get; set; }
            public Volume volume { get; set; }
        }

        public class Volume
        {
            public string id { get; set; }
            public string name { get; set; }
            public string status { get; set; }
            public int size { get; set; }
            public string description { get; set; }
            public string volume_type { get; set; }
            public string created_at { get; set; }
            public Dictionary<string, object> metadata { get; set; }
        }

        // 1. Tạo Volume từ Image
        public async Task<(bool success, string message, string content, string newToken)> CreateVolumeFromImageAsync(
            string token,
            string username,
            string password,
            string volumeName,
            string imageId,
            int sizeGb = 5)
        {
            string currentToken = token;
            var body = new
            {
                volume = new
                {
                    name = volumeName,
                    size = sizeGb,
                    image_id = imageId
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

                string resContent = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, response.ReasonPhrase, resContent, currentToken);
            }
            return (false, "Retry thất bại", "", currentToken);
        }

        // 2. Lấy thông tin Volume
        public async Task<(bool success, string content, string newToken)> GetVolumeAsync(
            string token,
            string username,
            string password,
            string volumeId)
        {
            string currentToken = token;
            string getUrl = $"{URL}/{volumeId}";

            for (int i = 0; i < 3; i++)
            {
                var response = await http.GetAsync(getUrl, currentToken);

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

        // 3. Lấy danh sách Volumes
        public async Task<(bool success, string content, string newToken)> GetVolumesAsync(
            string token,
            string username,
            string password)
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

        // 4. Xóa Volume
        public async Task<(bool success, string message, string newToken)> DeleteVolumeAsync(
            string token,
            string username,
            string password,
            string volumeId)
        {
            string currentToken = token;
            string deleteUrl = $"{URL}/{volumeId}";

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
    }
}
