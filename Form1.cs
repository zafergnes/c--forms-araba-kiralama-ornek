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
    public partial class Form1 : Form
    {
        araba araba= new araba();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fLogin login = new fLogin();
            login.ShowDialog();
            //this.Visible = false;

            if (login.durum != "basarili")
                this.Close();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            araba a=new araba();
            a.ShowDialog();
        }
    }
}

