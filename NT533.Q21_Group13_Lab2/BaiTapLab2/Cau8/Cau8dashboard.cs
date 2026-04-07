using Newtonsoft.Json.Linq;
using NT533.Q21_Group13_Lab2.Network;
using static NT533.Q21_Group13_Lab2.Network.FloatingIpService;
using static NT533.Q21_Group13_Lab2.Network.LoadBalancerService;

namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau8

{
    public partial class Cau8dashboard : Form
    {
        private string _token;
        private readonly string _username;
        private readonly string _password;
        public Cau8dashboard(string token, string username, string password)

        {
            _token = token;
            _username = username;
            _password = password;

            InitializeComponent();
            LoadLoadBalancer();
        }
        private async void LoadLoadBalancer()
        {
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "ID", Name = "LB_Col_ID", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Name", Name = "LB_Col_Name", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "IP", Name = "LB_Col_IP", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Availability Zone", Name = "LB_Col_AZ", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Operating Status", Name = "LB_Col_OS", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Provisioning Status", Name = "LB_Col_PS", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });
            DGV_LBs.Columns.Add(new DataGridViewTextBoxColumn() { HeaderText = "Admin State Up", Name = "LB_Col_ASU", AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells });

            LoadBalancerService loadBalancerService = new LoadBalancerService();
            var lbres = await loadBalancerService.GetLoadBalancerAsync(_token, _username, _password, null);
            if (lbres.Item1)
            {
                var lbdata = Newtonsoft.Json.JsonConvert.DeserializeObject<LoadBalancerResponse>(lbres.Item2);
                foreach (var item in lbdata.loadbalancers)
                {
                    int index = DGV_LBs.Rows.Add(
                        item.id,
                        item.name,
                        item.vip_address,
                        item.availability_zone == null ? "-" : item.availability_zone,
                        item.operating_status,
                        item.provisioning_status,
                        item.admin_state_up
                        );
                }
            }
            else
            {
                MessageBox.Show("Lấy danh sách Load Balancer thất bại!\n" + lbres.Item2);
            }
        }

        private async Task<List<(string id, string ipaddress)>> LoadFloatingIPsByInstance(string insid)
        {
            var service = new FloatingIpService();
            var res = await service.GetFloatingIPAsync(_token, _username, _password);

            if (res.Item1)
            {
                var data = Newtonsoft.Json.JsonConvert.DeserializeObject<FloatingIPResponse>(res.Item2);

                List<(string id, string ipaddress)> result = new List<(string, string)>();

                foreach (var fip in data.floatingips)
                {
                    // check floating ip đã gán cho instance này
                    if (fip.port_details != null && fip.port_details.device_id == insid)
                    {
                        result.Add((fip.id, fip.floating_ip_address));
                    }
                }

                return result;
            }
            else
            {
                return null;
            }
        }

        private async void DGV_LBs_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string id = DGV_LBs.Rows[e.RowIndex].Cells[0].Value.ToString();
            List<Pool> pools = new List<Pool>();
            //MessageBox.Show(id);
            var lbService = new LoadBalancerService();

            var res = await lbService.GetLoadBalancerAsync(_token, _username, _password, id);

            if (res.Item1)
            {
                var lbdata = Newtonsoft.Json.JsonConvert.DeserializeObject<LoadBalancerResponse>(res.Item2);
                pools = lbdata.loadbalancer.pools;
            }

        }
    }
}
