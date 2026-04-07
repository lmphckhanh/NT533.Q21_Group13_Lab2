using NT533.Q21_Group13_Lab2.Compute;
using NT533.Q21_Group13_Lab2.Storage;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau4
{
    public partial class CreateInstance : Form
    {
        private string _token;
        private string _username;
        private string _password;
        private InstanceService _instanceService;
        private ImageService _imageService;
        private FlavorService _flavorService;
        private Network.NetworkService _networkService;
        private VolumeService _volumeService;

        private Dictionary<string, string> _imageMap = new Dictionary<string, string>();
        private Dictionary<string, string> _flavorMap = new Dictionary<string, string>();
        private Dictionary<string, string> _networkMap = new Dictionary<string, string>();
        private Dictionary<string, string> _volumeMap = new Dictionary<string, string>();

        public CreateInstance(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
            _instanceService = new InstanceService();
            _imageService = new ImageService();
            _flavorService = new FlavorService();
            _networkService = new Network.NetworkService();
            _volumeService = new VolumeService();
        }

        private void CreateInstance_Load(object sender, EventArgs e)
        {
            LoadImages();
            LoadVolumes();
            LoadFlavors();
            LoadNetworks();
        }

        private async void LoadImages()
        {
            try
            {
                var (success, content) = await _imageService.GetImageAsync(_token, _username, _password);

                if (success)
                {
                    var jsonResponse = JObject.Parse(content);
                    var images = jsonResponse["images"] as JArray;

                    cmbImage.Items.Clear();
                    _imageMap.Clear();
                    cmbImage.Items.Add("(Chọn Image)");

                    if (images != null)
                    {
                        foreach (var image in images)
                        {
                            string id = image["id"]?.ToString() ?? "";
                            string name = image["name"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(id))
                            {
                                _imageMap[name] = id;
                                cmbImage.Items.Add(name);
                            }
                        }

                        if (cmbImage.Items.Count > 0)
                            cmbImage.SelectedIndex = 0;
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi tải Image: " + content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi LoadImages: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadVolumes()
        {
            try
            {
                var (success, content, newToken) = await _volumeService.GetVolumesAsync(_token, _username, _password);
                _token = newToken;

                if (success)
                {
                    var jsonResponse = JObject.Parse(content);
                    var volumes = jsonResponse["volumes"] as JArray;

                    cmbVolume.Items.Clear();
                    _volumeMap.Clear();
                    cmbVolume.Items.Add("(Chọn Volume Boot)");

                    if (volumes != null && volumes.Count > 0)
                    {
                        foreach (var volume in volumes)
                        {
                            string id = volume["id"]?.ToString() ?? "";
                            string name = volume["name"]?.ToString() ?? "";

                            // Nếu name rỗng, dùng ID làm display name
                            if (string.IsNullOrEmpty(name))
                                name = id.Substring(0, Math.Min(12, id.Length)); // 12 ký tự đầu của ID

                            if (!string.IsNullOrEmpty(id))
                            {
                                _volumeMap[name] = id;
                                cmbVolume.Items.Add(name);
                            }
                        }

                        if (_volumeMap.Count == 0)
                        {
                            MessageBox.Show("Tải volumes thất bại", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy volumes nào.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi tải Volume: " + content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi LoadVolumes: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadFlavors()
        {
            try
            {
                var (success, content) = await _flavorService.GetFlavorAsync(_token, _username, _password);

                if (success)
                {
                    var jsonResponse = JObject.Parse(content);
                    var flavors = jsonResponse["flavors"] as JArray;

                    cmbFlavor.Items.Clear();
                    _flavorMap.Clear();

                    if (flavors != null)
                    {
                        foreach (var flavor in flavors)
                        {
                            string id = flavor["id"]?.ToString() ?? "";
                            string name = flavor["name"]?.ToString() ?? "";
                            _flavorMap[name] = id;
                            cmbFlavor.Items.Add(name);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi tải Flavor: " + content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void LoadNetworks()
        {
            try
            {
                var (success, content, newToken) = await _networkService.GetNetworkAsync(_token, _username, _password);
                _token = newToken;

                if (success)
                {
                    var jsonResponse = JObject.Parse(content);
                    var networks = jsonResponse["networks"] as JArray ?? jsonResponse["network"] as JArray;

                    cmbNetwork.Items.Clear();
                    _networkMap.Clear();

                    if (networks != null)
                    {
                        foreach (var network in networks)
                        {
                            string id = network["id"]?.ToString() ?? "";
                            string name = network["name"]?.ToString() ?? "";
                            if (string.IsNullOrEmpty(id))
                                continue;

                            if (string.IsNullOrEmpty(name))
                                name = id.Substring(0, Math.Min(12, id.Length));

                            _networkMap[name] = id;
                            cmbNetwork.Items.Add(name);
                        }

                        if (cmbNetwork.Items.Count > 0)
                            cmbNetwork.SelectedIndex = 0;
                    }

                    if (_networkMap.Count == 0)
                        MessageBox.Show("Không tìm thấy Network nào để tạo Instance.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi tải Network: " + content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            string instanceName = txtInstanceName.Text.Trim();
            string selectedImageName = cmbImage.SelectedItem != null ? cmbImage.SelectedItem.ToString() : "";
            string imageId = !string.IsNullOrEmpty(selectedImageName) && selectedImageName != "(Chọn Image)" && _imageMap.ContainsKey(selectedImageName) ? _imageMap[selectedImageName] : "";
            string selectedVolumeName = cmbVolume.SelectedItem != null ? cmbVolume.SelectedItem.ToString() : "";
            string volumeId = !string.IsNullOrEmpty(selectedVolumeName) && selectedVolumeName != "(Chọn Volume Boot)" && _volumeMap.ContainsKey(selectedVolumeName) ? _volumeMap[selectedVolumeName] : "";
            string flavorId = cmbFlavor.SelectedItem != null ? _flavorMap.ContainsKey(cmbFlavor.SelectedItem.ToString()) ? _flavorMap[cmbFlavor.SelectedItem.ToString()] : "" : "";
            string networkId = cmbNetwork.SelectedItem != null ? _networkMap.ContainsKey(cmbNetwork.SelectedItem.ToString()) ? _networkMap[cmbNetwork.SelectedItem.ToString()] : "" : "";

            if (string.IsNullOrEmpty(instanceName))
            {
                MessageBox.Show("Vui lòng nhập tên Instance", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(volumeId))
            {
                MessageBox.Show("Vui lòng chọn Volume Boot", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(imageId))
            {
                MessageBox.Show("Vui lòng chọn Image", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(flavorId))
            {
                MessageBox.Show("Vui lòng chọn Flavor", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(networkId))
            {
                MessageBox.Show("Vui lòng chọn Network (bắt buộc)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnCreate.Enabled = false;
                btnCreate.Text = "Đang tạo Instance...";

                var metadata = new Dictionary<string, string>
                {
                    ["image_id"] = imageId,
                    ["image_name"] = selectedImageName,
                    ["volume_id"] = volumeId,
                    ["volume_name"] = selectedVolumeName,
                    ["network_id"] = networkId,
                    ["network_name"] = cmbNetwork.SelectedItem?.ToString() ?? ""
                };

                // Tạo Instance từ Boot Volume đã chọn
                var (instanceSuccess, instanceMessage, instanceContent, newToken3) = await _instanceService.CreateInstanceFromBootVolumeAsync(
                    _token, _username, _password, instanceName, flavorId, volumeId, networkId, metadata);
                _token = newToken3;

                if (instanceSuccess)
                {
                    MessageBox.Show("Tạo Instance thành công! Vui lòng vào 'Liệt kê Instance' để xem chi tiết.", 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtInstanceName.Text = "";
                    cmbImage.SelectedIndex = -1;
                    cmbVolume.SelectedIndex = 0;
                    cmbFlavor.SelectedIndex = -1;
                    cmbNetwork.SelectedIndex = -1;
                }
                else
                {
                    MessageBox.Show("Lỗi: " + instanceMessage + "\n" + instanceContent, 
                        "Lỗi tạo Instance", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreate.Enabled = true;
                btnCreate.Text = "Tạo Instance";
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
