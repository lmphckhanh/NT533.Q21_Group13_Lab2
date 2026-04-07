using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau1;
using System;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau1
{
    public partial class Cau1Dashboard : Form
    {
        private string _token;
        private string _username;
        private string _password;

        public Cau1Dashboard(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
        }

        // 1. Sửa lại hàm này để gọi đúng Form Image
        private void btnImage_Click(object sender, EventArgs e)
        {
            // Thay 'Flavor' bằng 'Image'
            using (Image frmImage = new Image(_token, _username, _password))
            {
                frmImage.ShowDialog();
            }
        }

        // 2. Hàm này giữ nguyên để gọi Form Flavor
        private void btnFlavor_Click(object sender, EventArgs e)
        {
            using (Flavor frmFlavor = new Flavor(_token, _username, _password))
            {
                frmFlavor.ShowDialog();
            }
        }
    }
}