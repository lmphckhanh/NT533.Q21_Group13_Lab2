using NT533.Q21_Group13_Lab2.Compute;
using Newtonsoft.Json.Linq;
using System;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau4
{
    public partial class InstanceDashboard : Form
    {
        private string _token;
        private string _username;
        private string _password;

        public InstanceDashboard(string token, string username, string password)
        {
            InitializeComponent();
            _token = token;
            _username = username;
            _password = password;
        }

        private void btnListInstance_Click(object sender, EventArgs e)
        {
            using (Instance frmInstance = new Instance(_token, _username, _password))
            {
                frmInstance.ShowDialog();
            }
        }

        private void btnCreateInstance_Click(object sender, EventArgs e)
        {
            using (CreateInstance frmCreateInstance = new CreateInstance(_token, _username, _password))
            {
                frmCreateInstance.ShowDialog();
            }
        }
    }
}
