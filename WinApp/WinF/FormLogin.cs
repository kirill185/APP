using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinF
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text=="asd" && textBox2.Text=="123")
            {
            MessageBox.Show("Зашел ");
            Form1 Form1 = new Form1();
            this.Hide();
            Form1.ShowDialog();
            }
            else
            {
                MessageBox.Show("Проверь лог и пар");
            }

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
        
    }
}
