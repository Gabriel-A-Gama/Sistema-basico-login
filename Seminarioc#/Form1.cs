using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Seminarioc_
{
    public partial class Form1 : Form
    {
        private string usernameFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "login.txt");
        public Form1()
        {
            InitializeComponent();
        }
        string LinkServidor = "http://localhost/seminario/";
        private void button1_Click(object sender, EventArgs e)
        {
            using (WebClient wb = new WebClient())
            {
               string Resposta = wb.DownloadString(LinkServidor + "login.php?usuario=" +
    textBox1.Text + "&senha=" + textBox2.Text);
                // Label4.Text = Resposta;
                if (Resposta.Contains("Logado"))
                {

                    MessageBox.Show("Logado!", "Login Wolf", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    logado logado = new logado();       
                    logado.user = textBox1.Text;  
                    this.Hide();
                    logado.Show();

                }
                else if (Resposta.Contains("Erro: parametros nao informados."))
                {
                    MessageBox.Show("Login não informado!", "Login Wolf", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Login incorreto", "Login Wolf", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists(usernameFilePath))
            {
                string[] credentials = File.ReadAllLines(usernameFilePath);
                if (credentials.Length >= 2)
                {
                    string username = credentials[0];
                    string password = credentials[1];
                    textBox1.Text = username;
                    textBox2.Text = password;
                    checkBox1.Checked = true;
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                string username = textBox1.Text;
                string password = textBox2.Text;
                File.WriteAllLines(usernameFilePath, new[] { username, password });
            }
        }
    }
}
