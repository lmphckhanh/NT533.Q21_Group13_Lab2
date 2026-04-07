using Newtonsoft.Json.Linq;
using NT533.Q21._1_Lab2;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau1;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau3;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau4;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau5;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau6;
using NT533.Q21_Group13_Lab2.BaiTapLab2.Cau8;
using NT533.Q21_Group13_Lab2.Compute;
using NT533.Q21_Group13_Lab2.Identify;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace NT533.Q21_Group13_Lab2
{

    public partial class Main : Form
    {
        private string _username;
        private string _password;
        private string _token;
        private Form _loginForm;

        public Main((string name, string pass, string token) userInfo, Form loginForm)
        {
            InitializeComponent();

            _username = userInfo.name;
            _password = userInfo.pass;
            _token = userInfo.token; // Đây chính là token bạn lấy được khi login
            _loginForm = loginForm;
        }

        private async void button9_Click(object sender, EventArgs e)
        {
            TokenService service = new TokenService();

            // Sử dụng thông tin đã lưu để lấy token
            var (success, result) = await service.GetTokenAsync(_username, _password);

            if (success)
            {
                // Mở form Token và truyền chuỗi Token vào
                Token tokenForm = new Token(result);
                tokenForm.ShowDialog(); // Dùng ShowDialog để hiện đè lên Main
            }
            else
            {
                MessageBox.Show("Không lấy được token: " + result);
            }
        }

        private async void Btn_Cau1_Click(object sender, EventArgs e)
        {
            // Phải gọi Dashboard của Câu 1, không được gọi Flavor
            Cau1Dashboard frm = new Cau1Dashboard(_token, _username, _password);
            frm.ShowDialog();
        }

        private void Btn_Cau2_Click(object sender, EventArgs e)
        {
            NetworkForm netForm = new NetworkForm(_token, _username, _password);
            netForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu chưa có Token (người dùng chưa nhấn nút "Lấy Token")
            if (string.IsNullOrEmpty(_token))
            {
                MessageBox.Show("Vui lòng nhấn 'Lấy Token' trước khi thực hiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Khởi tạo RouterForm và truyền 3 tham số: token, username, password
            // Lưu ý: Đảm bảo các biến _token, _username, _password đã được khai báo và có giá trị ở Main
            using (RouterForm frmRouter = new RouterForm(_token, _username, _password))
            {
                // Hiển thị Form dưới dạng cửa sổ hội thoại
                frmRouter.ShowDialog();

                // Sau khi đóng RouterForm, nếu có cập nhật token mới thì gán lại cho Main (tùy chọn)
                // _token = frmRouter.GetUpdatedToken(); 
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu chưa có Token (người dùng chưa nhấn nút "Lấy Token")
            if (string.IsNullOrEmpty(_token))
            {
                MessageBox.Show("Vui lòng nhấn 'Lấy Token' trước khi thực hiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Khởi tạo InstanceDashboard và truyền 3 tham số: token, username, password
            InstanceDashboard frmInstance = new InstanceDashboard(_token, _username, _password);
            frmInstance.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_token))
            {
                MessageBox.Show("Vui lòng nhấn 'Lấy Token' trước khi thực hiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new Cau5Dashboard(_token, _username, _password))
            {
                frm.ShowDialog();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_token))
            {
                MessageBox.Show("Vui lòng nhấn 'Lấy Token' trước khi thực hiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new Cau6Dashboard(_token, _username, _password))
            {
                frm.ShowDialog();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_token))
            {
                MessageBox.Show("Vui lòng nhấn 'Lấy Token' trước khi thực hiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new Cau7dashboard(_token, _username, _password))
            {
                frm.ShowDialog();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_token))
            {
                MessageBox.Show("Vui lòng nhấn 'Lấy Token' trước khi thực hiện!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new Cau8dashboard(_token, _username, _password))
            {
                frm.ShowDialog();
            }
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
