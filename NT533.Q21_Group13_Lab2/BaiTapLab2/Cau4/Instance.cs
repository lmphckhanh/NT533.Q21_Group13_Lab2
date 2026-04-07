using NT533.Q21_Group13_Lab2.Compute;
using Newtonsoft.Json.Linq;
using System;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau4
{
    public partial class Instance : Form
    {
        private string _token;
        private string _username;
        private string _password;
        private InstanceService _instanceService;

        public Instance(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
            _instanceService = new InstanceService();
        }

        private void Instance_Load(object sender, EventArgs e)
        {
            LoadInstanceList();
        }

        private async void LoadInstanceList()
        {
            try
            {
                btnRefresh.Enabled = false;
                btnRefresh.Text = "Đang tải...";

                var (success, content, newToken) = await _instanceService.GetInstanceAsync(_token, _username, _password);
                _token = newToken;

                if (success)
                {
                    var jsonResponse = JObject.Parse(content);
                    var instances = jsonResponse["servers"] as JArray ?? jsonResponse["server"] as JArray;

                    dataGridViewInstances.Rows.Clear();

                    if (instances != null && instances.Count > 0)
                    {
                        foreach (var instance in instances)
                        {
                            string id = instance["id"]?.ToString() ?? "";
                            string name = instance["name"]?.ToString() ?? "";
                            string status = instance["status"]?.ToString() ?? "";
                            string image = GetTokenValue(instance["image"]);
                            string flavor = GetTokenValue(instance["flavor"]);

                            dataGridViewInstances.Rows.Add(id, name, status, image, flavor);
                        }
                        labelStatus.Text = $"Tổng cộng: {instances.Count} Instance";
                    }
                    else
                    {
                        labelStatus.Text = "Không có Instance nào";
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi: " + content, "Lỗi tải dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    labelStatus.Text = "Lỗi khi tải danh sách";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                labelStatus.Text = "Lỗi khi tải danh sách";
            }
            finally
            {
                btnRefresh.Enabled = true;
                btnRefresh.Text = "Làm mới";
            }
        }

        private static string GetTokenValue(JToken token)
        {
            if (token == null) return "";

            if (token.Type == JTokenType.Object)
            {
                return token["id"]?.ToString()
                    ?? token["name"]?.ToString()
                    ?? token.ToString();
            }

            return token.ToString();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInstanceList();
        }

        private async void btnDeleteInstance_Click(object sender, EventArgs e)
        {
            if (dataGridViewInstances.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một Instance để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string instanceId = dataGridViewInstances.SelectedRows[0].Cells[0].Value.ToString();
            string instanceName = dataGridViewInstances.SelectedRows[0].Cells[1].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn xóa Instance '{instanceName}' không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    btnDeleteInstance.Enabled = false;
                    btnDeleteInstance.Text = "Đang xóa...";

                    var (success, message, newToken) = await _instanceService.DeleteInstanceAsync(_token, _username, _password, instanceId);
                    _token = newToken;

                    if (success)
                    {
                        MessageBox.Show("Xóa Instance thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadInstanceList();
                    }
                    else
                    {
                        MessageBox.Show("Lỗi: " + message, "Lỗi xóa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    btnDeleteInstance.Enabled = true;
                    btnDeleteInstance.Text = "Xóa";
                }
            }
        }

        private async void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (dataGridViewInstances.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một Instance để xem chi tiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string instanceId = dataGridViewInstances.SelectedRows[0].Cells[0].Value.ToString();

                var (success, content, newToken) = await _instanceService.GetInstanceDetailAsync(_token, _username, _password, instanceId);
                _token = newToken;

                if (success)
                {
                    textBoxDetails.Text = JObject.Parse(content).ToString();
                }
                else
                {
                    MessageBox.Show("Lỗi: " + content, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
