using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.HttpHelper;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace NT533.Q21_Group13_Lab2.Network
{
    internal class SecurityGroupService
    {
        private readonly HttpHelperService http = new HttpHelperService();
        private const string URL = "https://cloud-network.uitiot.vn/v2.0/security-groups";
        private const string RULE_URL = "https://cloud-network.uitiot.vn/v2.0/security-group-rules";

        public async Task<(bool success, string content, string newToken)> GetSecurityGroupsAsync(string token, string username, string password)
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

        public async Task<(bool success, string message, string content, string newToken)> CreateSecurityGroupAsync(
            string token, string username, string password, string name, string description = null)
        {
            string currentToken = token;
            var body = new
            {
                security_group = new
                {
                    name = name,
                    description = description ?? name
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

            return (false, "Retry tạo Security Group thất bại", "", currentToken);
        }

        public async Task<(bool success, string message, string content, string newToken)> CreateSecurityGroupRuleAsync(
            string token, string username, string password,
            string securityGroupId, string direction, string ethertype,
            string protocol = null, int? portMin = null, int? portMax = null, string remoteIpPrefix = null)
        {
            string currentToken = token;
            var rule = new Dictionary<string, object>
            {
                ["security_group_id"] = securityGroupId,
                ["direction"] = direction,
                ["ethertype"] = ethertype
            };

            if (!string.IsNullOrEmpty(protocol)) rule["protocol"] = protocol;
            if (portMin.HasValue) rule["port_range_min"] = portMin.Value;
            if (portMax.HasValue) rule["port_range_max"] = portMax.Value;
            if (!string.IsNullOrEmpty(remoteIpPrefix)) rule["remote_ip_prefix"] = remoteIpPrefix;

            var body = new { security_group_rule = rule };
            string json = JsonConvert.SerializeObject(body);

            for (int i = 0; i < 3; i++)
            {
                var response = await http.PostAsync(RULE_URL, json, currentToken);

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var tokenRes = await new TokenService().GetTokenAsync(username, password);
                    if (tokenRes.Item1) { currentToken = tokenRes.Item2; continue; }
                    return (false, "Lỗi xác thực", "", currentToken);
                }

                string content = await response.Content.ReadAsStringAsync();
                return (response.IsSuccessStatusCode, response.ReasonPhrase, content, currentToken);
            }

            return (false, "Retry tạo Security Group Rule thất bại", "", currentToken);
        }
    }
}
