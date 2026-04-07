using Newtonsoft.Json;
using NT533.Q21_Group13_Lab2.Compute; // Namespace chứa ImageService
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

// ĐẢM BẢO NAMESPACE NÀY GIỐNG HỆT TRONG FILE DESIGNER
namespace NT533.Q21_Group13_Lab2.BaiTapLab2
{
    public partial class Image : Form
    {
        private string _token;
        private string _username;
        private string _password;

        public Image(string token, string username, string password)
        {
            InitializeComponent(); // Nếu dòng này hết gạch đỏ là bạn đã thành công
            _token = token;
            _username = username;
            _password = password;
        }

        private async void Image_Load(object sender, EventArgs e)
        {
            await LoadImageData();
        }

        private async Task LoadImageData()
        {
            ImageService service = new ImageService();
            // Truyền đủ 3 tham số như ImageService yêu cầu
            var result = await service.GetImageAsync(_token, _username, _password);

            if (result.Item1)
            {
                var response = JsonConvert.DeserializeObject<ImageService.ImageResponse>(result.Item2);
                if (response != null)
                {
                    // dgvImages giờ đây sẽ không còn báo lỗi "does not exist"
                    dgvImages.DataSource = response.images;
                    dgvImages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            else
            {
                MessageBox.Show("Lỗi: " + result.Item2);
            }
        }

        // Hàm này sinh ra do bạn lỡ double click vào bảng trong Designer, cứ để trống là được
        private void dgvImages_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}