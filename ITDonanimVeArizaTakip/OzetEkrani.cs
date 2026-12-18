using System;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ITDonanimVeArizaTakip
{
    public partial class OzetEkrani : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-QD70PR5\SQLEXPRESS01;Initial Catalog=IT_DonanimDB;Integrated Security=True");

        public OzetEkrani()
        {
            InitializeComponent();
        }

        private void OzetEkrani_Load(object sender, EventArgs e)
        {
            try
            {
                baglanti.Open();

                SqlCommand komutPersonel = new SqlCommand("SELECT COUNT(*) FROM Personeller", baglanti);
                lblPersonelSayisi.Text = komutPersonel.ExecuteScalar().ToString();

                SqlCommand komutDepo = new SqlCommand("SELECT COUNT(*) FROM Cihazlar WHERE ZimmetDurumu = 'Depoda'", baglanti);
                lblDepoSayisi.Text = komutDepo.ExecuteScalar().ToString();

                SqlCommand komutZimmet = new SqlCommand("SELECT COUNT(*) FROM Cihazlar WHERE ZimmetDurumu = 'Zimmetli'", baglanti);
                lblZimmetSayisi.Text = komutZimmet.ExecuteScalar().ToString();

                SqlCommand komutAriza = new SqlCommand("SELECT COUNT(*) FROM Cihazlar WHERE ZimmetDurumu = 'Arızalı'", baglanti);
                lblArizaSayisi.Text = komutAriza.ExecuteScalar().ToString();

                baglanti.Close();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veritabanından sayılar çekilirken hata oluştu: " + hata.Message, "SQL Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == System.Data.ConnectionState.Open) baglanti.Close();
            }
        }
    }
}