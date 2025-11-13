using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace araba_kiralama
{
    public partial class araba : Form
    {
        
        public araba()
        {
            InitializeComponent();
        }
        public void kapat()
        {
            fLogin login = new fLogin();
            login.Close();
        }

        int secilen;
        private void araba_Load(object sender, EventArgs e)
        {
            kapat();

            listele();
        }
        public static string conn_str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog = araba_kirala; Integrated Security = True; Connect Timeout = 30; Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
        SqlConnection connection = new SqlConnection(conn_str);
        public void listele()
        {
            SqlConnection conn = new SqlConnection(conn_str);
            if (connection.State == ConnectionState.Closed) 
            {
                connection.Open();
            }
            SqlCommand command = new SqlCommand();
            command.Connection = connection;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "listele";

            SqlDataAdapter da = new SqlDataAdapter(command);
            DataTable dt = new DataTable();


            da.Fill(dt);
            

            dataGridView1.DataSource = dt;

            command.Dispose();
            connection.Close();
        }

        private void button4_Click(object sender, EventArgs e)//resim seçme
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Resim Dosyaları |*.jpg;*.png;*.tif| Tüm Dosyalar |*.*";
            ofd.ShowDialog();
            pictureBox1.ImageLocation = ofd.FileName;
        }
        public void ekle(string plaka,string marka,string model,int uretim_yili,string km,string yakit_turu,int ucret,string durum,string resim)
        {
            SqlConnection conn = new SqlConnection(conn_str);
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }
            SqlCommand command = new SqlCommand();
            command.Connection = connection;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "ekle";

            command.Parameters.AddWithValue("@plaka", plaka);
            command.Parameters.AddWithValue("@marka", marka);
            command.Parameters.AddWithValue("@model", model);
            command.Parameters.AddWithValue("@uretim_yili", uretim_yili);
            command.Parameters.AddWithValue("@km", km);
            command.Parameters.AddWithValue("@yakit_turu", yakit_turu);
            command.Parameters.AddWithValue("@ucret", ucret);
            command.Parameters.AddWithValue("@durum", durum);
            command.Parameters.AddWithValue("@resim", resim);

            int h = command.ExecuteNonQuery();
            if (h > 0) {
                MessageBox.Show("Başarılı");
            }
            else
            {
                MessageBox.Show("Başarısız");
            }

            command.Dispose();
            connection.Close();

        }
        public void guncelle(string plaka, string marka, string model, int uretim_yili, string km, string yakit_turu, int ucret, string durum, string resim,int id)
        {
            SqlConnection conn = new SqlConnection(conn_str);
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }
            SqlCommand command = new SqlCommand();
            command.Connection = connection;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "guncelle";

            command.Parameters.AddWithValue("@plaka", plaka);
            command.Parameters.AddWithValue("@marka", marka);
            command.Parameters.AddWithValue("@model", model);
            command.Parameters.AddWithValue("@uretim_yili", uretim_yili);
            command.Parameters.AddWithValue("@km", km);
            command.Parameters.AddWithValue("@yakit_turu", yakit_turu);
            command.Parameters.AddWithValue("@ucret", ucret);
            command.Parameters.AddWithValue("@durum", durum);
            command.Parameters.AddWithValue("@resim", resim);
            command.Parameters.AddWithValue("@id", id);

            int h = command.ExecuteNonQuery();
            if (h > 0)
            {
                MessageBox.Show("Başarılı");
            }
            else
            {
                MessageBox.Show("Başarısız");
            }

            command.Dispose();
            connection.Close();
            listele();
        }
        public void getir(int secilen)
        {
            SqlConnection conn = new SqlConnection(conn_str);
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }
            SqlCommand command = new SqlCommand();
            command.Connection = connection;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "getir";

            command.Parameters.AddWithValue("@id",secilen);

            SqlDataReader dr = command.ExecuteReader();

            while (dr.Read())
            {
                txtPlaka.Text = dr[1].ToString();
                txtMarka.Text = dr[2].ToString();
                txtModel.Text = dr[3].ToString();
                txtYil.Text = dr[4].ToString();
                txtKm.Text = dr[5].ToString();
                txtYakit.Text = dr[6].ToString();
                txtUcret.Text = dr[7].ToString();
                comboBox1.Text = dr[8].ToString();
                pictureBox1.ImageLocation = dr[9].ToString();
            }
            dr.Close();
            
            command.Dispose();
            connection.Close();

        }
        public void sil(int secilen) 
        {
            SqlConnection conn = new SqlConnection(conn_str);
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }
            SqlCommand command = new SqlCommand();
            command.Connection = connection;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = "sil";

            command.Parameters.AddWithValue("@id", secilen);

            int h = command.ExecuteNonQuery();
            if (h > 0)
            {
                MessageBox.Show("Başarılı");
            }
            else
            {
                MessageBox.Show("Başarısız");
            }

            command.Dispose();
            connection.Close();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            int uretim_yili=Convert.ToInt32(txtYil.Text);
            int ucret=Convert.ToInt32(txtUcret.Text);
            string img_loc = pictureBox1.ImageLocation;
            ekle(txtPlaka.Text,txtMarka.Text,txtModel.Text,uretim_yili,txtKm.Text,txtYakit.Text,ucret,comboBox1.Text,img_loc);
            listele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex>-1)
                {
                    secilen = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString());
                    getir(secilen);
                }
            }
            catch (Exception)
            {

              
            }

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex > -1)
                {
                    secilen = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].FormattedValue.ToString());
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Lütfen bir araba seçiniz");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {   

            int uretim_yili = Convert.ToInt32(txtYil.Text);
            int ucret = Convert.ToInt32(txtUcret.Text);
            string img_loc = pictureBox1.ImageLocation;
            guncelle(txtPlaka.Text, txtMarka.Text, txtModel.Text, uretim_yili, txtKm.Text, txtYakit.Text, ucret, comboBox1.Text, img_loc, secilen);

        }

        private void button3_Click(object sender, EventArgs e)
        {
            sil(secilen);
            listele();
        }
    }
}

