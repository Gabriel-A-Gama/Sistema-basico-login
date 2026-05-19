using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Seminarioc_
{
    public partial class logado : Form
    {
        public string user;
        public logado()
        {
            InitializeComponent();
        }
       
        private void logado_Load(object sender, EventArgs e)
        {
            label1.Text = "Olá: " + user;
            label1.Parent = pictureBox1;
            label1.BackColor = Color.Transparent;
        }
    }
}
