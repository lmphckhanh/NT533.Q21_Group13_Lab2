using NT533.Q21_Group13_Lab2.Network; // Đảm bảo gọi đúng Service
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2
{
    public partial class CreateNetwork : Form
    {
        private string _token;
        private string _username;
        private string _password;
        private string _networkId;

        // Constructor nhận dữ liệu từ NetworkForm truyền sang
        public CreateNetwork(string token, string username, string password, string networkId)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
            _networkId = networkId;

            // Khởi tạo giá trị cho ComboBox nếu chưa có trong Designer
            if (cbIpVersion.Items.Count == 0)
            {
                cbIpVersion.Items.Add("IPv4");
                cbIpVersion.Items.Add("IPv6");
            }
            cbIpVersion.SelectedIndex = 0; // Mặc định chọn IPv4
        }

        private async void btnCreate_Click(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ các Control bạn đã đặt tên
            string name = txtSubnetName.Text.Trim();
            string cidr = txtNetworkAddress.Text.Trim();
            string gateway = txtGatewayIp.Text.Trim();

            // Xử lý IP Version: Lấy số "4" từ "IPv4" hoặc "6" từ "IPv6"
            // Vì SubnetService của bạn dùng int.Parse() nên cần chuyển về dạng chuỗi số
            string ipVersion = cbIpVersion.Text.Replace("IPv", "");

            // 2. Kiểm tra tính hợp lệ cơ bản
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(cidr))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Subnet Name và Network Address!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Vô hiệu hóa nút bấm để tránh gửi yêu cầu trùng lặp
            btnCreate.Enabled = false;

            try
            {
                // Khởi tạo Service
                SubnetService service = new SubnetService();

                // 3. Gọi hàm PostSubnetAsync từ SubnetService
                // Tham số truyền vào khớp với file SubnetService.cs bạn đã sửa
                var result = await service.PostSubnetAsync(
                    _token,
                    _username,
                    _password,
                    name,
                    cidr,
                    _networkId,
                    ipVersion,
                    gateway
                );

                if (result.success)
                {
                    MessageBox.Show("Tạo Subnet thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Trả về DialogResult.OK để Form cha biết cần Load lại dữ liệu
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Hiển thị nội dung lỗi trả về từ API (result.content)
                    MessageBox.Show("Lỗi từ hệ thống:\n" + result.content, "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnCreate.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnCreate.Enabled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Hàm này có thể xóa nếu đã chuyển link sang hàm dưới
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Đây là hàm mà Designer của bạn đang thực sự gọi khi bấm nút Create
        private async void btnCreate_Click_1(object sender, EventArgs e)
        {
            // Gọi lại logic từ hàm btnCreate_Click 
            // Hoặc copy toàn bộ nội dung từ btnCreate_Click dán vào đây
            btnCreate_Click(sender, e);
        }

        // Đây là hàm mà Designer của bạn đang thực sự gọi khi bấm nút Cancel
        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}