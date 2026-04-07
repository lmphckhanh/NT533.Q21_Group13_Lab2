using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Network;
using System;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2
{
    public partial class Addnetwork : Form
    {
        private string _token;
        private string _username;
        private string _password;

        public Addnetwork(string token, string username, string password, string networkId = null)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
            // networkId không cần thiết ở đây vì ta sẽ lấy ID mới sau khi tạo Network
        }

        // ĐÂY LÀ HÀM CHỨNG NĂNG CHÍNH CHO NÚT CREATE
        private async void btnCreateNetwork_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ giao diện
            string networkName = tbNetworkName.Text.Trim();
            bool isAdminStateUp = cbAdminState.Checked;
            bool isCreateSubnet = cbCreateSubnet.Checked;

            // 2. Kiểm tra đầu vào
            if (string.IsNullOrEmpty(networkName))
            {
                MessageBox.Show("Vui lòng nhập tên Network!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCreateNetwork.Enabled = false; // Khóa nút tránh spam

            try
            {
                NetworkService service = new NetworkService();

                // 3. Gọi Service tạo Network (truyền đủ 5 tham số)
                var result = await service.PostNetworkAsync(_token, _username, _password, networkName, isAdminStateUp);

                if (result.success)
                {
                    _token = result.newToken; // Cập nhật token mới

                    // 4. Nếu người dùng chọn tạo kèm Subnet
                    if (isCreateSubnet)
                    {
                        string newNetId = ParseNetworkId(result.content);

                        if (!string.IsNullOrEmpty(newNetId))
                        {
                            // Mở Form tạo Subnet và truyền ID Network vừa nhận được
                            using (var frmSubnet = new CreateNetwork(_token, _username, _password, newNetId))
                            {
                                frmSubnet.ShowDialog();
                            }
                        }
                    }

                    MessageBox.Show("Tạo Network thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK; // Trả về OK để NetworkForm load lại bảng
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lỗi từ OpenStack: " + result.message, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCreateNetwork.Enabled = true; // Mở lại nút nếu có lỗi xảy ra
            }
        }

        private string ParseNetworkId(string jsonContent)
        {
            try
            {
                if (string.IsNullOrEmpty(jsonContent)) return null;
                // Parse JSON để lấy ID của network vừa tạo
                dynamic data = JsonConvert.DeserializeObject(jsonContent);
                return data.network.id;
            }
            catch
            {
                return null;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCreateNetwork_Click_1(object sender, EventArgs e)
        {
            btnCreateNetwork_Click(sender, e);
        }
    }
}