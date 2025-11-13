using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace araba_kiralama
{
    public partial class fLogin : Form
    {
        
        public fLogin()
        {
            InitializeComponent();
        }

        public string durum = "basarisiz";
        private void btnGrs_Click(object sender, EventArgs e)
        {
            if (txt_Kad.Text == "admin" && txt_pw.Text == "admin")
            {

                durum = "basarili";
                this.Close();              


            }
            else
            {
                MessageBox.Show("Hatalı kullanıcı adı veya şifre");
            }
        }
        private void fLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnGrs_Click_1(object sender, EventArgs e)
        {

        }

        private void txt_Kad_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                txt_pw.Focus();
            }
        }

        private void txt_pw_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btnGrs_Click(sender, e);
            }
        }
    }
}
