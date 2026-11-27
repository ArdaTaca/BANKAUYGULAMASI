using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace BANKAUYGULAMASI
{
    public partial class Form2 : Form
        
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-RNELQQI\SQL2025;Initial Catalog=BankaUygulamasiSQL;Integrated Security=True;TrustServerCertificate=True");
        public Form2()
        {
            InitializeComponent();
        }
        public string hesapno;
        private void Form2_Load(object sender, EventArgs e)
        {
            baglanti.Open();
            txtHesapNo.Text = hesapno; //lblhesapno olucakti yanlış yazdım 
            SqlCommand komut = new SqlCommand("select * from TBLKISILER where HESAPNO=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", txtHesapNo.Text);
            SqlDataReader dr = komut.ExecuteReader();
            if (dr.Read())
            {
                txtAdSoyad.Text = dr[1] + " " + dr[2];
                txtTc.Text = dr[3].ToString();
                txtTelefon.Text = dr[4].ToString();
                

            }
            baglanti.Close();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //artan
            baglanti.Open();
            SqlCommand komut = new SqlCommand("UPDATE tblhesap SET bakıye = bakıye+@p1 WHERE HESAPNO=@p2", baglanti);
            komut.Parameters.AddWithValue("@p1", decimal.Parse(textBox2.Text));
            komut.Parameters.AddWithValue("@p2", txtHesapNo.Text);
            komut.ExecuteNonQuery();
            baglanti.Close();


            MessageBox.Show("Para Yatırma İşlemi Başarılı");

            //eksilen

            baglanti.Open();
            SqlCommand komut2 = new SqlCommand("update tblhesap set bakiye = bakiye-@p1 where hesapno=@p2", baglanti);
            komut2.Parameters.AddWithValue("@p1", decimal.Parse(textBox2.Text));
            komut2.Parameters.AddWithValue("@p2", txtHesapNo.Text);
            komut2.ExecuteNonQuery();
            baglanti.Close();
        }
    }
}
