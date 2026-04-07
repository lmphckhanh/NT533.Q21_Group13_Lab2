using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Compute; // Namespace chứa FlavorService
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau1
{
    public partial class Flavor : Form
    {
        private string _token;
        private string _username;
        private string _password;

        // 1. Sửa Constructor để nhận đủ tham số xác thực
        public Flavor(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
        }

        // 2. Sự kiện Load của Form
        private async void Flavor_Load(object sender, EventArgs e)
        {
            await LoadFlavorData();
        }

        // 3. Hàm lấy dữ liệu và đổ vào DataGridView
        private async Task LoadFlavorData()
        {
            try
            {
                FlavorService service = new FlavorService();

                // Gọi API lấy danh sách chi tiết (RAM, VCPU, Disk)
                var result = await service.GetFlavorAsync(_token, _username, _password);

                if (result.Item1) // Nếu success == true
                {
                    var response = JsonConvert.DeserializeObject<FlavorService.FlavorResponse>(result.Item2);

                    if (response != null && response.flavors != null)
                    {
                        // Giả định bạn đã kéo DataGridView tên dgvFlavors vào giao diện
                        dgvFlavors.DataSource = response.flavors;

                        // Định dạng lại tên cột cho dễ đọc
                        SetupDataGridView();
                    }
                }
                else
                {
                    MessageBox.Show("Lỗi lấy dữ liệu: " + result.Item2);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message);
            }
        }

        private void SetupDataGridView()
        {
            if (dgvFlavors.Columns.Count > 0)
            {
                dgvFlavors.Columns["id"].HeaderText = "ID";
                dgvFlavors.Columns["name"].HeaderText = "Flavor Name";
                dgvFlavors.Columns["vcpus"].HeaderText = "VCPUs";
                dgvFlavors.Columns["ram"].HeaderText = "RAM (MB)";
                dgvFlavors.Columns["disk"].HeaderText = "Root Disk (GB)";
                dgvFlavors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
    }
}