using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ITDonanimVeArizaTakip
{
    public partial class ArizaTakipEkrani : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-QD70PR5\SQLEXPRESS01;Initial Catalog=IT_DonanimDB;Integrated Security=True");

        public ArizaTakipEkrani()
        {
            InitializeComponent();
        }

        private void ArizaTakipEkrani_Load(object sender, EventArgs e)
        {
            CihazlariDoldur();
            ArizalariListele();
        }

        void CihazlariDoldur()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT ID, Marka + ' ' + Model + ' (' + CihazAdi + ')' AS CihazBilgi FROM Cihazlar", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            guna2ComboBox1.DisplayMember = "CihazBilgi";
            guna2ComboBox1.ValueMember = "ID";
            guna2ComboBox1.DataSource = dt;
        }

        void ArizalariListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT a.ID, c.Marka + ' ' + c.Model AS Cihaz, a.ArizaAciklamasi, a.BildirimTarihi, a.CozumDurumu FROM Arizalar a INNER JOIN Cihazlar c ON a.CihazID = c.ID", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            guna2DataGridView1.DataSource = dt;

            guna2DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2ComboBox1.SelectedIndex == -1 || string.IsNullOrWhiteSpace(guna2TextBox1.Text))
                {
                    MessageBox.Show("Lütfen arızalı cihazı seçin ve sorun açıklamasını yazın.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();

                SqlCommand komut = new SqlCommand("INSERT INTO Arizalar (CihazID, ArizaAciklamasi, BildirimTarihi, CozumDurumu) VALUES (@p1, @p2, @p3, @p4)", baglanti);
                komut.Parameters.AddWithValue("@p1", guna2ComboBox1.SelectedValue);
                komut.Parameters.AddWithValue("@p2", guna2TextBox1.Text);
                komut.Parameters.AddWithValue("@p3", DateTime.Now);
                komut.Parameters.AddWithValue("@p4", "Beklemede");
                komut.ExecuteNonQuery();

                int secilenCihazID = Convert.ToInt32(guna2ComboBox1.SelectedValue);
                SqlCommand komutGuncelle = new SqlCommand("UPDATE Cihazlar SET ZimmetDurumu='Arızalı' WHERE ID=@id", baglanti);
                komutGuncelle.Parameters.AddWithValue("@id", secilenCihazID);
                komutGuncelle.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Arıza kaydı başarıyla oluşturuldu!", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                guna2TextBox1.Clear();
                ArizalariListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.CurrentRow == null || guna2DataGridView1.CurrentRow.Index == -1)
                {
                    MessageBox.Show("Lütfen tablodan çözülen arızayı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int secilenArizaID = Convert.ToInt32(guna2DataGridView1.CurrentRow.Cells[0].Value);

                baglanti.Open();

                SqlCommand komutAriza = new SqlCommand("UPDATE Arizalar SET CozumDurumu='Çözüldü' WHERE ID=@id", baglanti);
                komutAriza.Parameters.AddWithValue("@id", secilenArizaID);
                komutAriza.ExecuteNonQuery();

                SqlCommand komutCihaz = new SqlCommand("UPDATE Cihazlar SET ZimmetDurumu='Depoda' WHERE ID=(SELECT CihazID FROM Arizalar WHERE ID=@id)", baglanti);
                komutCihaz.Parameters.AddWithValue("@id", secilenArizaID);
                komutCihaz.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Arıza çözüldü olarak işaretlendi ve cihaz onarılıp depoya eklendi!", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                ArizalariListele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)guna2DataGridView1.DataSource;
            if (dt != null)
            {
                string aranan = txtArama.Text.Trim();
                dt.DefaultView.RowFilter = string.Format("Cihaz LIKE '%{0}%' OR ArizaAciklamasi LIKE '%{0}%'", aranan);
            }
        }
    }
}