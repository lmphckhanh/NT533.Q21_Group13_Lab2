using NT533.Q21_Group13_Lab2.Compute;
using NT533.Q21_Group13_Lab2.Network;
using NT533.Q21_Group13_Lab2.Storage;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau6
{
    public class Cau6Dashboard : Form
    {
        private string _token;
        private readonly string _username;
        private readonly string _password;

        private readonly NetworkService _networkService = new NetworkService();
        private readonly SecurityGroupService _securityGroupService = new SecurityGroupService();
        private readonly ImageService _imageService = new ImageService();
        private readonly VolumeService _volumeService = new VolumeService();
        private readonly FlavorService _flavorService = new FlavorService();
        private readonly InstanceService _instanceService = new InstanceService();
        private readonly PortService _portService = new PortService();
        private readonly FloatingIpService _floatingIpService = new FloatingIpService();

        private readonly Dictionary<string, string> _internalNetworkMap = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _externalNetworkMap = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _securityGroupMap = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _imageMap = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _volumeMap = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _flavorMap = new Dictionary<string, string>();

        private TextBox txtInstanceName;
        private ComboBox cmbInternalNetwork;
        private ComboBox cmbExternalNetwork;
        private ComboBox cmbSecurityGroup;
        private ComboBox cmbImage;
        private ComboBox cmbVolume;
        private ComboBox cmbFlavor;
        private Button btnReload;
        private Button btnCreateVm;
        private TextBox txtLog;

        public Cau6Dashboard(string token, string username, string password)
        {
            _token = token;
            _username = username;
            _password = password;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Câu 6 - Tạo máy ảo";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(860, 620);

            var title = new Label
            {
                Text = "Tạo máy ảo, gắn Floating IP và cài Web bằng User Data",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 15)
            };
            Controls.Add(title);

            int labelX = 18;
            int inputX = 200;
            int y = 65;
            int row = 34;
            int width = 600;

            Controls.Add(MakeLabel("Instance name:", labelX, y));
            txtInstanceName = MakeTextBox("vm-web-01", inputX, y, width);
            Controls.Add(txtInstanceName);

            y += row;
            Controls.Add(MakeLabel("Internal network:", labelX, y));
            cmbInternalNetwork = MakeComboBox(inputX, y - 3, width);
            Controls.Add(cmbInternalNetwork);

            y += row;
            Controls.Add(MakeLabel("External network:", labelX, y));
            cmbExternalNetwork = MakeComboBox(inputX, y - 3, width);
            Controls.Add(cmbExternalNetwork);

            y += row;
            Controls.Add(MakeLabel("Security group:", labelX, y));
            cmbSecurityGroup = MakeComboBox(inputX, y - 3, width);
            Controls.Add(cmbSecurityGroup);

            y += row;
            Controls.Add(MakeLabel("Image:", labelX, y));
            cmbImage = MakeComboBox(inputX, y - 3, width);
            Controls.Add(cmbImage);

            y += row;
            Controls.Add(MakeLabel("Volume Boot:", labelX, y));
            cmbVolume = MakeComboBox(inputX, y - 3, width);
            Controls.Add(cmbVolume);

            y += row;
            Controls.Add(MakeLabel("Flavor:", labelX, y));
            cmbFlavor = MakeComboBox(inputX, y - 3, width);
            Controls.Add(cmbFlavor);

            btnReload = new Button
            {
                Text = "Tải dữ liệu",
                Location = new Point(200, 325),
                Size = new Size(140, 35)
            };
            btnReload.Click += async (s, e) => await LoadAllAsync();
            Controls.Add(btnReload);

            btnCreateVm = new Button
            {
                Text = "Tạo máy ảo",
                Location = new Point(360, 325),
                Size = new Size(140, 35)
            };
            btnCreateVm.Click += async (s, e) => await CreateVmAsync();
            Controls.Add(btnCreateVm);

            txtLog = new TextBox
            {
                Location = new Point(18, 380),
                Size = new Size(824, 200),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };
            Controls.Add(txtLog);

            Load += async (s, e) => await LoadAllAsync();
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

        private static ComboBox MakeComboBox(int x, int y, int width) => new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Location = new Point(x, y),
            Width = width
        };

        private void Log(string message)
        {
            txtLog.AppendText(message + Environment.NewLine);
        }

        private async Task LoadAllAsync()
        {
            await LoadNetworksAsync();
            await LoadSecurityGroupsAsync();
            await LoadImagesAsync();
            await LoadVolumesAsync();
            await LoadFlavorsAsync();
        }

        private async Task LoadNetworksAsync()
        {
            try
            {
                cmbInternalNetwork.Items.Clear();
                cmbExternalNetwork.Items.Clear();
                _internalNetworkMap.Clear();
                _externalNetworkMap.Clear();

                var (success, content, newToken) = await _networkService.GetNetworkAsync(_token, _username, _password);
                _token = newToken;
                if (!success)
                {
                    Log("Lỗi tải network: " + content);
                    return;
                }

                var json = JObject.Parse(content);
                var networks = json["networks"] as JArray;
                if (networks == null) return;

                foreach (var net in networks)
                {
                    string id = net["id"]?.ToString() ?? "";
                    string name = net["name"]?.ToString() ?? id;
                    bool external = net["router:external"]?.ToObject<bool>() == true;

                    if (string.IsNullOrEmpty(id)) continue;
                    if (string.IsNullOrEmpty(name)) name = id.Substring(0, Math.Min(12, id.Length));

                    if (external)
                    {
                        _externalNetworkMap[name] = id;
                        cmbExternalNetwork.Items.Add(name);
                    }
                    else
                    {
                        _internalNetworkMap[name] = id;
                        cmbInternalNetwork.Items.Add(name);
                    }
                }

                if (cmbInternalNetwork.Items.Count > 0) cmbInternalNetwork.SelectedIndex = 0;
                if (cmbExternalNetwork.Items.Count > 0) cmbExternalNetwork.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Log("Lỗi LoadNetworks: " + ex.Message);
            }
        }

        private async Task LoadSecurityGroupsAsync()
        {
            try
            {
                cmbSecurityGroup.Items.Clear();
                _securityGroupMap.Clear();

                var (success, content, newToken) = await _securityGroupService.GetSecurityGroupsAsync(_token, _username, _password);
                _token = newToken;
                if (!success)
                {
                    Log("Lỗi tải security groups: " + content);
                    return;
                }

                var json = JObject.Parse(content);
                var groups = json["security_groups"] as JArray;
                if (groups == null) return;

                foreach (var group in groups)
                {
                    string id = group["id"]?.ToString() ?? "";
                    string name = group["name"]?.ToString() ?? "";
                    if (string.IsNullOrEmpty(id)) continue;
                    if (string.IsNullOrEmpty(name)) name = id.Substring(0, Math.Min(12, id.Length));
                    _securityGroupMap[name] = id;
                    cmbSecurityGroup.Items.Add(name);
                }

                if (cmbSecurityGroup.Items.Count > 0) cmbSecurityGroup.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Log("Lỗi LoadSecurityGroups: " + ex.Message);
            }
        }

        private async Task LoadImagesAsync()
        {
            try
            {
                cmbImage.Items.Clear();
                _imageMap.Clear();
                cmbImage.Items.Add("(Chọn Image)");

                var (success, content) = await _imageService.GetImageAsync(_token, _username, _password);
                if (!success)
                {
                    Log("Lỗi tải Image: " + content);
                    return;
                }

                var json = JObject.Parse(content);
                var images = json["images"] as JArray;
                if (images == null) return;

                foreach (var image in images)
                {
                    string id = image["id"]?.ToString() ?? "";
                    string name = image["name"]?.ToString() ?? "";
                    if (string.IsNullOrEmpty(id)) continue;
                    if (string.IsNullOrEmpty(name)) name = id.Substring(0, Math.Min(12, id.Length));
                    _imageMap[name] = id;
                    cmbImage.Items.Add(name);
                }

                if (cmbImage.Items.Count > 0) cmbImage.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Log("Lỗi LoadImages: " + ex.Message);
            }
        }

        private async Task LoadVolumesAsync()
        {
            try
            {
                cmbVolume.Items.Clear();
                _volumeMap.Clear();
                cmbVolume.Items.Add("(Chọn Volume Boot)");

                var (success, content, newToken) = await _volumeService.GetVolumesAsync(_token, _username, _password);
                _token = newToken;
                if (!success)
                {
                    Log("Lỗi tải Volume: " + content);
                    return;
                }

                var json = JObject.Parse(content);
                var volumes = json["volumes"] as JArray;
                if (volumes == null) return;

                foreach (var volume in volumes)
                {
                    string id = volume["id"]?.ToString() ?? "";
                    string name = volume["name"]?.ToString() ?? "";
                    if (string.IsNullOrEmpty(id)) continue;
                    if (string.IsNullOrEmpty(name)) name = id.Substring(0, Math.Min(12, id.Length));
                    _volumeMap[name] = id;
                    cmbVolume.Items.Add(name);
                }

                if (cmbVolume.Items.Count > 0) cmbVolume.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Log("Lỗi LoadVolumes: " + ex.Message);
            }
        }

        private async Task LoadFlavorsAsync()
        {
            try
            {
                cmbFlavor.Items.Clear();
                _flavorMap.Clear();

                var (success, content) = await _flavorService.GetFlavorAsync(_token, _username, _password);
                if (!success)
                {
                    Log("Lỗi tải Flavor: " + content);
                    return;
                }

                var json = JObject.Parse(content);
                var flavors = json["flavors"] as JArray;
                if (flavors == null) return;

                foreach (var flavor in flavors)
                {
                    string id = flavor["id"]?.ToString() ?? "";
                    string name = flavor["name"]?.ToString() ?? "";
                    if (string.IsNullOrEmpty(id)) continue;
                    _flavorMap[name] = id;
                    cmbFlavor.Items.Add(name);
                }

                if (cmbFlavor.Items.Count > 0) cmbFlavor.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Log("Lỗi LoadFlavors: " + ex.Message);
            }
        }

        private async Task CreateVmAsync()
        {
            btnCreateVm.Enabled = false;
            btnReload.Enabled = false;
            try
            {
                string instanceName = txtInstanceName.Text.Trim();
                string internalNetworkName = cmbInternalNetwork.SelectedItem?.ToString() ?? "";
                string externalNetworkName = cmbExternalNetwork.SelectedItem?.ToString() ?? "";
                string securityGroupName = cmbSecurityGroup.SelectedItem?.ToString() ?? "";
                string imageName = cmbImage.SelectedItem?.ToString() ?? "";
                string volumeName = cmbVolume.SelectedItem?.ToString() ?? "";
                string flavorName = cmbFlavor.SelectedItem?.ToString() ?? "";

                if (string.IsNullOrWhiteSpace(instanceName))
                {
                    MessageBox.Show("Vui lòng nhập tên Instance.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(internalNetworkName) || !_internalNetworkMap.TryGetValue(internalNetworkName, out string internalNetworkId))
                {
                    MessageBox.Show("Vui lòng chọn Network nội bộ có sẵn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(externalNetworkName) || !_externalNetworkMap.TryGetValue(externalNetworkName, out string externalNetworkId))
                {
                    MessageBox.Show("Vui lòng chọn External Network có sẵn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(securityGroupName) || !_securityGroupMap.TryGetValue(securityGroupName, out string securityGroupId))
                {
                    MessageBox.Show("Vui lòng chọn Security Group có sẵn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(imageName) || imageName == "(Chọn Image)" || !_imageMap.TryGetValue(imageName, out string imageId))
                {
                    MessageBox.Show("Vui lòng chọn Image.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(volumeName) || volumeName == "(Chọn Volume Boot)" || !_volumeMap.TryGetValue(volumeName, out string volumeId))
                {
                    MessageBox.Show("Vui lòng chọn Volume Boot.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(flavorName) || !_flavorMap.TryGetValue(flavorName, out string flavorId))
                {
                    MessageBox.Show("Vui lòng chọn Flavor.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string userData = BuildUserDataScript();
                var metadata = new Dictionary<string, string>
                {
                    ["group"] = "NT533.Q21 Group13",
                    ["image_id"] = imageId,
                    ["volume_id"] = volumeId,
                    ["network_id"] = internalNetworkId,
                    ["external_network_id"] = externalNetworkId,
                    ["security_group_id"] = securityGroupId,
                    ["flavor_id"] = flavorId
                };

                Log("Tạo instance từ tài nguyên có sẵn...");
                var (success, message, content, newToken) = await _instanceService.CreateWebInstanceFromBootVolumeAsync(
                    _token, _username, _password, instanceName, flavorId, volumeId, internalNetworkId, securityGroupName, userData, metadata);
                _token = newToken;

                if (!success)
                {
                    MessageBox.Show("Tạo Instance thất bại: " + content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Log("Lỗi tạo instance: " + content);
                    return;
                }

                string instanceId = JObject.Parse(content)["server"]?["id"]?.ToString() ?? "";
                if (string.IsNullOrEmpty(instanceId))
                {
                    MessageBox.Show("Tạo Instance thành công nhưng không lấy được ID.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Log("Chờ port của instance...");
                string portId = await WaitForPortIdAsync(instanceId);
                if (string.IsNullOrEmpty(portId))
                {
                    MessageBox.Show("Tạo instance thành công nhưng chưa lấy được port để gắn Floating IP.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Log("Gắn Floating IP...");
                var floatingRes = await _floatingIpService.CreateAndAssociateFloatingIpAsync(_token, _username, _password, externalNetworkId, portId);
                _token = floatingRes.newToken;
                if (!floatingRes.success)
                {
                    MessageBox.Show("Gắn Floating IP thất bại: " + floatingRes.content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Log("Lỗi Floating IP: " + floatingRes.content);
                    return;
                }

                string floatingIp = JObject.Parse(floatingRes.content)["floatingip"]?["floating_ip_address"]?.ToString() ?? "";
                MessageBox.Show($"Tạo máy ảo thành công!\nFloating IP: {floatingIp}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Log("Hoàn tất.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log("Lỗi: " + ex.Message);
            }
            finally
            {
                btnCreateVm.Enabled = true;
                btnReload.Enabled = true;
            }
        }

        private string BuildUserDataScript()
        {
            return "#cloud-config\n" +
                   "package_update: true\n" +
                   "packages:\n" +
                   "  - apache2\n" +
                   "runcmd:\n" +
                   "  - systemctl enable apache2\n" +
                   "  - bash -lc 'IP=$(hostname -I | awk \"{print $1}\"); cat > /var/www/html/index.html <<EOF\n" +
                   "<html><head><title>Lab2 Cau6</title></head><body style=\"font-family:Arial;\">\n" +
                   "<h1>NT533.Q21 Group13</h1>\n" +
                   "<p>Web server on OpenStack VM.</p>\n" +
                   "<p>Instance IP: $IP</p>\n" +
                   "</body></html>\n" +
                   "EOF'\n" +
                   "  - systemctl restart apache2\n";
        }

        private async Task<string> WaitForPortIdAsync(string instanceId)
        {
            for (int i = 0; i < 12; i++)
            {
                var (success, content, newToken) = await _portService.GetPortsByDeviceIdAsync(_token, _username, _password, instanceId);
                _token = newToken;
                if (success)
                {
                    var json = JObject.Parse(content);
                    var ports = json["ports"] as JArray;
                    if (ports != null && ports.Count > 0)
                        return ports[0]["id"]?.ToString();
                }

                await Task.Delay(5000);
            }

            return null;
        }
    }
}
