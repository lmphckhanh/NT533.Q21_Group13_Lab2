using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Network;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau3
{
    public partial class RouterForm : Form
    {
        // LỖI CS0103: PHẢI KHAI BÁO BIẾN Ở ĐÂY
        private string _token;
        private string _username;
        private string _password;

        // Cập nhật Constructor để nhận dữ liệu từ Form cha
        public RouterForm(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
        }

        private async void RouterForm_Load(object sender, EventArgs e)
        {
            await LoadRouters();
        }

        // LỖI CS0103: THIẾU HÀM LoadRouters
        private async Task LoadRouters()
        {
            try
            {
                var service = new RouterService();
                var result = await service.GetRouterAsync(_token, _username, _password);

                if (result.success)
                {
                    _token = result.newToken;
                    var data = JsonConvert.DeserializeObject<RouterService.RouterResponse>(result.content);

                    dgvRouters.Rows.Clear();
                    if (data?.routers != null)
                    {
                        foreach (var r in data.routers)
                        {
                            dgvRouters.Rows.Add(
                                false,
                                r.name,
                                r.status,
                                r.external_gateway_info?.network_id ?? "-",
                                r.admin_state_up,
                                "-",
                                r.id
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // LỖI CS4033: THÊM TỪ KHÓA 'async' VÀO ĐÂY
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            dgvRouters.EndEdit();
            List<string> selectedIds = new List<string>();

            foreach (DataGridViewRow row in dgvRouters.Rows)
            {
                if (row.Cells[0].Value != null && Convert.ToBoolean(row.Cells[0].Value) == true)
                {
                    selectedIds.Add(row.Cells[6].Value.ToString());
                }
            }

            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một Router để xóa!");
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa {selectedIds.Count} Router đã chọn?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.No) return;

            var service = new RouterService();
            // Bây giờ đã có async nên await sẽ hết lỗi
            var res = await service.DeleteRouterAsync(_token, _username, _password, selectedIds);

            if (res.success)
            {
                _token = res.newToken;
                MessageBox.Show("Đã xóa thành công!");
                await LoadRouters();
            }
            else
            {
                MessageBox.Show("Lỗi khi xóa: " + res.message);
            }
        }

        private async void BtnCreate_Click(object sender, EventArgs e)
        {
            /// Mở Form CreateRouter và truyền các tham số cần thiết
            using (var frmCreate = new CreateRouter(_token, _username, _password))
            {
                // Hiển thị dưới dạng Dialog
                if (frmCreate.ShowDialog() == DialogResult.OK)
                {
                    // Nếu tạo thành công (DialogResult = OK), load lại danh sách Router
                    await LoadRouters();
                }
            }
        }
    }
}