using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Network;
using System;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau3
{
    public partial class CreateRouter : Form
    {
        private string _token;
        private string _username;
        private string _password;

        public CreateRouter(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
        }

        private async void btnCreateRouter_Click(object sender, EventArgs e)
        {
            string routerName = txtRouterName.Text.Trim();
            bool isAdminUp = chkAdminState.Checked;

            // LẤY GIÁ TRỊ ID (ValueMember) CHỨ KHÔNG LẤY TÊN HIỂN THỊ
            string networkId = cbExternalNetwork.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(routerName))
            {
                MessageBox.Show("Vui lòng nhập tên Router!");
                return;
            }

            var service = new RouterService();
            // Bây giờ networkId truyền đi sẽ là "8cf2-..." thay vì "Public_Net"
            var result = await service.PostRouterAsync(_token, _username, _password, routerName, isAdminUp, networkId);

            if (result.success)
            {
                MessageBox.Show("Tạo Router thành công!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Lỗi: " + result.message);
            }
        }

        private void btnCreateRouter_Click_1(object sender, EventArgs e)
        {
            btnCreateRouter_Click(sender, e);
        }
        private async void CreateRouter_Load(object sender, EventArgs e)
        {
            try
            {
                var netService = new NetworkService();
                // Gọi hàm lấy danh sách Network đã viết ở các câu trước
                var result = await netService.GetNetworkAsync(_token, _username, _password);

                if (result.success)
                {
                    // Parse chuỗi JSON trả về thành danh sách object
                    var data = JsonConvert.DeserializeObject<NetworkService.NetworkResponse>(result.content);

                    // Lọc ra các Network là mạng ngoài (External Network)
                    var externalNets = data.networks.Where(n => n.external == true).ToList();

                    // Đổ dữ liệu vào ComboBox
                    cbExternalNetwork.DataSource = externalNets;
                    cbExternalNetwork.DisplayMember = "name"; // Hiển thị tên (ví dụ: Public_Net) để người dùng chọn
                    cbExternalNetwork.ValueMember = "id";    // Giá trị thực tế khi lấy ra sẽ là ID (GUID)
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách mạng ngoài: " + ex.Message);
            }
        }
    }
}