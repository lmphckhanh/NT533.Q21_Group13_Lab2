using NT533.Q21_Group13_Lab2.Network;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau5
{
    public class Cau5Dashboard : Form
    {
        private string _token;
        private readonly string _username;
        private readonly string _password;

        private readonly NetworkService _networkService = new NetworkService();
        private readonly SubnetService _subnetService = new SubnetService();
        private readonly RouterService _routerService = new RouterService();
        private readonly SecurityGroupService _securityGroupService = new SecurityGroupService();

        private readonly Dictionary<string, string> _externalNetworkMap = new Dictionary<string, string>();

        private TextBox txtNetworkName;
        private TextBox txtSubnetName;
        private TextBox txtCidr;
        private TextBox txtGateway;
        private TextBox txtRouterName;
        private TextBox txtSecurityGroupName;
        private ComboBox cmbExternalNetwork;
        private Button btnSetup;
        private Button btnReload;
        private TextBox txtLog;

        public Cau5Dashboard(string token, string username, string password)
        {
            _token = token;
            _username = username;
            _password = password;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Câu 5 - Thiết lập mạng";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(760, 560);

            var title = new Label
            {
                Text = "Thiết lập Network / Subnet / Router / Security Group",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 15)
            };

            int labelX = 18;
            int inputX = 200;
            int y = 65;
            int row = 36;
            int width = 500;

            Controls.Add(title);

            Controls.Add(MakeLabel("Network name:", labelX, y));
            txtNetworkName = MakeTextBox("nhomXX_net", inputX, y, width);
            Controls.Add(txtNetworkName);

            y += row;
            Controls.Add(MakeLabel("Subnet name:", labelX, y));
            txtSubnetName = MakeTextBox("nhomXX_subnet", inputX, y, width);
            Controls.Add(txtSubnetName);

            y += row;
            Controls.Add(MakeLabel("CIDR:", labelX, y));
            txtCidr = MakeTextBox("10.10.0.0/24", inputX, y, width);
            Controls.Add(txtCidr);

            y += row;
            Controls.Add(MakeLabel("Gateway IP:", labelX, y));
            txtGateway = MakeTextBox("", inputX, y, width);
            Controls.Add(txtGateway);

            y += row;
            Controls.Add(MakeLabel("Router name:", labelX, y));
            txtRouterName = MakeTextBox("nhomXX_router", inputX, y, width);
            Controls.Add(txtRouterName);

            y += row;
            Controls.Add(MakeLabel("Security Group:", labelX, y));
            txtSecurityGroupName = MakeTextBox("nhomXX_default_sg", inputX, y, width);
            Controls.Add(txtSecurityGroupName);

            y += row;
            Controls.Add(MakeLabel("External network:", labelX, y));
            cmbExternalNetwork = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(inputX, y - 3),
                Width = width,
            };
            Controls.Add(cmbExternalNetwork);

            btnReload = new Button
            {
                Text = "Tải External Network",
                Location = new Point(200, 320),
                Size = new Size(160, 35)
            };
            btnReload.Click += async (s, e) => await LoadExternalNetworksAsync();
            Controls.Add(btnReload);

            btnSetup = new Button
            {
                Text = "Thiết lập mạng",
                Location = new Point(380, 320),
                Size = new Size(160, 35)
            };
            btnSetup.Click += async (s, e) => await SetupTopologyAsync();
            Controls.Add(btnSetup);

            txtLog = new TextBox
            {
                Location = new Point(18, 375),
                Size = new Size(722, 160),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };
            Controls.Add(txtLog);

            Load += async (s, e) => await LoadExternalNetworksAsync();
        }

        private static Label MakeLabel(string text, int x, int y) => new Label
        {
            Text = text,
            Location = new Point(x, y + 3),
            AutoSize = true
        };

        private static TextBox MakeTextBox(string text, int x, int y, int width) => new TextBox
        {
            Text = text,
            Location = new Point(x, y),
            Width = width
        };

        private void Log(string message)
        {
            txtLog.AppendText(message + Environment.NewLine);
        }

        private async System.Threading.Tasks.Task LoadExternalNetworksAsync()
        {
            try
            {
                cmbExternalNetwork.Items.Clear();
                _externalNetworkMap.Clear();

                var (success, content, newToken) = await _networkService.GetNetworkAsync(_token, _username, _password);
                if (success)
                {
                    var json = JObject.Parse(content);
                    var networks = json["networks"] as JArray;
                    if (networks != null)
                    {
                        foreach (var net in networks)
                        {
                            bool external = net["router:external"]?.ToObject<bool>() == true;
                            string id = net["id"]?.ToString() ?? "";
                            string name = net["name"]?.ToString() ?? id;
                            if (external && !string.IsNullOrEmpty(id))
                            {
                                if (string.IsNullOrEmpty(name))
                                    name = id.Substring(0, Math.Min(12, id.Length));
                                _externalNetworkMap[name] = id;
                                cmbExternalNetwork.Items.Add(name);
                            }
                        }
                    }

                    if (cmbExternalNetwork.Items.Count > 0)
                        cmbExternalNetwork.SelectedIndex = 0;
                    else
                        Log("Không tìm thấy external network.");
                }
                else
                {
                    Log("Lỗi tải external network: " + content);
                }
            }
            catch (Exception ex)
            {
                Log("Lỗi LoadExternalNetworks: " + ex.Message);
            }
        }

        private async System.Threading.Tasks.Task SetupTopologyAsync()
        {
            btnSetup.Enabled = false;
            btnReload.Enabled = false;
            try
            {
                string networkName = txtNetworkName.Text.Trim();
                string subnetName = txtSubnetName.Text.Trim();
                string cidr = txtCidr.Text.Trim();
                string gateway = txtGateway.Text.Trim();
                string routerName = txtRouterName.Text.Trim();
                string sgName = txtSecurityGroupName.Text.Trim();
                string externalNetName = cmbExternalNetwork.SelectedItem?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(networkName) || string.IsNullOrWhiteSpace(subnetName) || string.IsNullOrWhiteSpace(cidr) || string.IsNullOrWhiteSpace(routerName) || string.IsNullOrWhiteSpace(sgName) || string.IsNullOrWhiteSpace(externalNetName))
                {
                    MessageBox.Show("Vui lòng nhập đủ thông tin và chọn External Network.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!_externalNetworkMap.TryGetValue(externalNetName, out string externalNetId))
                {
                    MessageBox.Show("Không lấy được ID của External Network.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Log("1) Tạo Network...");
                var networkRes = await _networkService.PostNetworkAsync(_token, _username, _password, networkName, true);
                _token = networkRes.newToken;
                if (!networkRes.success)
                {
                    Log("   Lỗi: " + networkRes.message);
                    MessageBox.Show("Tạo Network thất bại: " + networkRes.content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string networkId = JObject.Parse(networkRes.content)["network"]?["id"]?.ToString() ?? "";
                Log("   OK: " + networkId);

                Log("2) Tạo Subnet...");
                var subnetRes = await _subnetService.PostSubnetAsync(_token, _username, _password, subnetName, cidr, networkId, "4", gateway);
                _token = subnetRes.newToken;
                if (!subnetRes.success)
                {
                    Log("   Lỗi: " + subnetRes.content);
                    MessageBox.Show("Tạo Subnet thất bại: " + subnetRes.content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string subnetId = JObject.Parse(subnetRes.content)["subnet"]?["id"]?.ToString() ?? "";
                Log("   OK: " + subnetId);

                Log("3) Tạo Router...");
                var routerRes = await _routerService.PostRouterAsync(_token, _username, _password, routerName, true, externalNetId);
                _token = routerRes.newToken;
                if (!routerRes.success)
                {
                    Log("   Lỗi: " + routerRes.content);
                    MessageBox.Show("Tạo Router thất bại: " + routerRes.content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string routerId = JObject.Parse(routerRes.content)["router"]?["id"]?.ToString() ?? "";
                Log("   OK: " + routerId);

                Log("4) Gắn interface router vào subnet...");
                var ifaceRes = await _routerService.AddRouterInterfaceAsync(_token, _username, _password, routerId, subnetId);
                _token = ifaceRes.newToken;
                if (!ifaceRes.success)
                {
                    Log("   Lỗi: " + ifaceRes.content);
                    MessageBox.Show("Gắn interface Router thất bại: " + ifaceRes.content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Log("   OK");

                Log("5) Tạo Security Group...");
                var sgRes = await _securityGroupService.CreateSecurityGroupAsync(_token, _username, _password, sgName, "Security group mặc định cho VM");
                _token = sgRes.newToken;
                if (!sgRes.success)
                {
                    Log("   Lỗi: " + sgRes.content);
                    MessageBox.Show("Tạo Security Group thất bại: " + sgRes.content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string sgId = JObject.Parse(sgRes.content)["security_group"]?["id"]?.ToString() ?? "";
                Log("   OK: " + sgId);

                Log("6) Thêm rule cơ bản cho Security Group...");
                await _securityGroupService.CreateSecurityGroupRuleAsync(_token, _username, _password, sgId, "ingress", "IPv4", "icmp");
                await _securityGroupService.CreateSecurityGroupRuleAsync(_token, _username, _password, sgId, "ingress", "IPv4", "tcp", 22, 22);
                await _securityGroupService.CreateSecurityGroupRuleAsync(_token, _username, _password, sgId, "ingress", "IPv4", "tcp", 80, 80);
                await _securityGroupService.CreateSecurityGroupRuleAsync(_token, _username, _password, sgId, "ingress", "IPv4", "tcp", 443, 443);
                await _securityGroupService.CreateSecurityGroupRuleAsync(_token, _username, _password, sgId, "egress", "IPv4");

                MessageBox.Show("Thiết lập mạng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Log("Hoàn tất.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log("Lỗi: " + ex.Message);
            }
            finally
            {
                btnSetup.Enabled = true;
                btnReload.Enabled = true;
            }
        }
    }
}
