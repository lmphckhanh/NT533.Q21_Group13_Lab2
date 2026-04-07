using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Network;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2
{
    public partial class NetworkForm : Form
    {
        private string _token;
        private string _username;
        private string _password;

        // Constructor nhận dữ liệu từ Form Main truyền sang
        public NetworkForm(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;

            // Đảm bảo DataGridView đã được cấu hình các cột trong Designer
            // Hoặc gọi hàm SetupDataGridView ở đây
        }

        // Sự kiện khi Form load lần đầu
        private async void NetworkForm_Load(object sender, EventArgs e)
        {
            await LoadNetworks();
        }

        // Hàm tải danh sách Network (Dùng cho cả lúc mới mở và sau khi xóa)
        private async Task LoadNetworks()
        {
            try
            {
                var service = new NetworkService();
                var result = await service.GetNetworkAsync(_token, _username, _password);

                if (result.success)
                {
                    _token = result.newToken; // Cập nhật token mới nếu có
                    var data = JsonConvert.DeserializeObject<NetworkService.NetworkResponse>(result.content);

                    dgvNetworks.Rows.Clear();
                    if (data != null && data.networks != null)
                    {
                        foreach (var net in data.networks)
                        {
                            // Thứ tự các cột: Select (Checkbox), Name, Subnets, Shared, External, Status, AdminState, ID (Ẩn)
                            dgvNetworks.Rows.Add(
                                false,
                                net.name,
                                string.Join(", ", net.subnets),
                                net.shared,
                                net.external,
                                net.status,
                                net.admin_state_up,
                                net.id
                            );
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi lấy danh sách Network: " + result.content);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // Nút XÓA (Delete) - Sửa lỗi CS0815
        private async void button2_Click(object sender, EventArgs e)
        {
            dgvNetworks.EndEdit();
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.No) return;

            var service = new NetworkService();
            bool hasDeleted = false;

            foreach (DataGridViewRow row in dgvNetworks.Rows)
            {
                if (row.Cells[0].Value != null && Convert.ToBoolean(row.Cells[0].Value) == true)
                {
                    if (row.Cells[7].Value != null)
                    {
                        string id = row.Cells[7].Value.ToString();
                        // CẬP NHẬT: Truyền thêm username/password để Service có thể refresh token
                        var res = await service.DeleteNetworkAsync(_token, _username, _password, id);
                        if (res.success)
                        {
                            hasDeleted = true;
                            _token = res.newToken; // Cập nhật token mới
                        }
                    }
                }
            }

            if (hasDeleted)
            {
                MessageBox.Show("Xóa thành công!");
                await LoadNetworks();
            }
        }

        // Nút TẠO MỚI (Add) - Sửa lỗi CS7036
        private async void Btn_Add_Click(object sender, EventArgs e)
        {
            // CẬP NHẬT: Truyền đủ 4 tham số cho Addnetwork
            using (var addForm = new Addnetwork(_token, _username, _password, null))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    await LoadNetworks();
                }
            }
        }

        // Nút REFRESH (Nếu cần)
        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadNetworks();
        }
    }
}