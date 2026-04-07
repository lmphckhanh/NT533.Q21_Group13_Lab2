using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT533.Q21_Group13_Lab2
{
    public partial class Token : Form
    {
   public Token(string tokenValue)
    {
        InitializeComponent();
        
        // Gán giá trị token nhận được vào TextBox
        txtToken.Text = tokenValue;
    }

        private void txtToken_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
