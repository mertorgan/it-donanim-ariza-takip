using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITDonanimVeArizaTakip
{
    public partial class ZimmetIslemleri : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-QD70PR5\SQLEXPRESS01;Initial Catalog=IT_DonanimDB;Integrated Security=True");

        DataTable yazdirilacakZimmetler = new DataTable();
        string seciliPersonel = "";

        public ZimmetIslemleri()
        {
            InitializeComponent();
        }

        void PersonelleriListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Personeller", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        void AcilirKutulariDoldur()
        {
            SqlDataAdapter daPersonel = new SqlDataAdapter("SELECT ID, Ad + ' ' + Soyad AS TamAd FROM Personeller", baglanti);
            DataTable dtPersonel = new DataTable();
            daPersonel.Fill(dtPersonel);
            comboBox1.DisplayMember = "TamAd";
            comboBox1.ValueMember = "ID";
            comboBox1.DataSource = dtPersonel;

            SqlDataAdapter daCihaz = new SqlDataAdapter("SELECT ID, Marka + ' ' + Model + ' (' + CihazAdi + ')' AS CihazBilgi FROM Cihazlar WHERE ZimmetDurumu LIKE '%Depoda%'", baglanti);
            DataTable dtCihaz = new DataTable();
            daCihaz.Fill(dtCihaz);
            comboBox2.DisplayMember = "CihazBilgi";
            comboBox2.ValueMember = "ID";
            comboBox2.DataSource = dtCihaz;

            SqlDataAdapter daZimmetli = new SqlDataAdapter("SELECT ID, Marka + ' ' + Model + ' (' + CihazAdi + ')' AS CihazBilgi FROM Cihazlar WHERE ZimmetDurumu = 'Zimmetli'", baglanti);
            DataTable dtZimmetli = new DataTable();
            daZimmetli.Fill(dtZimmetli);
            comboBox3.DisplayMember = "CihazBilgi";
            comboBox3.ValueMember = "ID";
            comboBox3.DataSource = dtZimmetli;

            comboBox3.Enabled = dtZimmetli.Rows.Count > 0;
        }

        private void ZimmetIslemleri_Load(object sender, EventArgs e)
        {
            PersonelleriListele();
            AcilirKutulariDoldur();

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 20, 35);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Lütfen ad, soyad ve departman alanlarını eksiksiz doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO Personeller (Ad, Soyad, Departman) VALUES (@p1, @p2, @p3)", baglanti);
                komut.Parameters.AddWithValue("@p1", textBox1.Text);
                komut.Parameters.AddWithValue("@p2", textBox2.Text);
                komut.Parameters.AddWithValue("@p3", textBox3.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Yeni personel başarıyla eklendi!", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                PersonelleriListele();
                AcilirKutulariDoldur();
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Personel kaydı sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox1.SelectedIndex == -1 || comboBox2.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen personel ve cihaz seçtiğinizden emin olun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();

                SqlCommand komutZimmet = new SqlCommand("INSERT INTO Zimmetler (PersonelAdSoyad, CihazBilgisi, ZimmetTarihi) VALUES (@p1, @p2, @p3)", baglanti);
                komutZimmet.Parameters.AddWithValue("@p1", comboBox1.Text);
                komutZimmet.Parameters.AddWithValue("@p2", comboBox2.Text);
                komutZimmet.Parameters.AddWithValue("@p3", DateTime.Now);
                komutZimmet.ExecuteNonQuery();

                int secilenCihazID = Convert.ToInt32(comboBox2.SelectedValue);
                SqlCommand komutGuncelle = new SqlCommand("UPDATE Cihazlar SET ZimmetDurumu='Zimmetli' WHERE ID=@id", baglanti);
                komutGuncelle.Parameters.AddWithValue("@id", secilenCihazID);
                komutGuncelle.ExecuteNonQuery();

                // Log tablosuna kayıt ekle
                SqlCommand komutLog = new SqlCommand("INSERT INTO ZimmetGecmisi (PersonelAdSoyad, CihazBilgisi, IslemTuru, IslemTarihi) VALUES (@p1, @p2, 'Zimmetlendi', @p3)", baglanti);
                komutLog.Parameters.AddWithValue("@p1", comboBox1.Text);
                komutLog.Parameters.AddWithValue("@p2", comboBox2.Text);
                komutLog.Parameters.AddWithValue("@p3", DateTime.Now);
                komutLog.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Cihaz başarıyla personele zimmetlendi! Artık 'Tutanak Yazdır' butonuna basarak çıktı alabilirsiniz.", "Zimmet Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AcilirKutulariDoldur();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Zimmetleme sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBox3.SelectedIndex == -1)
                {
                    MessageBox.Show("Lütfen iade alınacak cihazı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();

                int iadeCihazID = Convert.ToInt32(comboBox3.SelectedValue);
                string iadeCihazBilgisi = comboBox3.Text;

                // Silmeden önce cihazın kimde olduğunu çekip logluyoruz
                SqlCommand komutKimde = new SqlCommand("SELECT TOP 1 PersonelAdSoyad FROM Zimmetler WHERE CihazBilgisi=@bilgi", baglanti);
                komutKimde.Parameters.AddWithValue("@bilgi", iadeCihazBilgisi);
                object sonuc = komutKimde.ExecuteScalar();
                string iadeEdenPersonel = sonuc != null ? sonuc.ToString() : "Bilinmiyor";

                SqlCommand komutLog = new SqlCommand("INSERT INTO ZimmetGecmisi (PersonelAdSoyad, CihazBilgisi, IslemTuru, IslemTarihi) VALUES (@p1, @p2, 'İade Alındı', @p3)", baglanti);
                komutLog.Parameters.AddWithValue("@p1", iadeEdenPersonel);
                komutLog.Parameters.AddWithValue("@p2", iadeCihazBilgisi);
                komutLog.Parameters.AddWithValue("@p3", DateTime.Now);
                komutLog.ExecuteNonQuery();

                SqlCommand komutDurum = new SqlCommand("UPDATE Cihazlar SET ZimmetDurumu='Depoda' WHERE ID=@id", baglanti);
                komutDurum.Parameters.AddWithValue("@id", iadeCihazID);
                komutDurum.ExecuteNonQuery();

                SqlCommand komutSil = new SqlCommand("DELETE FROM Zimmetler WHERE CihazBilgisi=@bilgi", baglanti);
                komutSil.Parameters.AddWithValue("@bilgi", iadeCihazBilgisi);
                komutSil.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Cihaz personelden teslim alındı ve depoya eklendi!", "İade Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                AcilirKutulariDoldur();
            }
            catch (Exception hata)
            {
                MessageBox.Show("İade işlemi sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = satir.Cells["Ad"].Value.ToString();
                textBox2.Text = satir.Cells["Soyad"].Value.ToString();
                textBox3.Text = satir.Cells["Departman"].Value.ToString();
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;
            if (dt != null)
            {
                string aranan = txtArama.Text.Trim();
                dt.DefaultView.RowFilter = string.Format("Ad LIKE '%{0}%' OR Soyad LIKE '%{0}%'", aranan);
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font baslikFont = new Font("Arial", 16, FontStyle.Bold);
            Font altBaslikFont = new Font("Arial", 12, FontStyle.Bold);
            Font icerikFont = new Font("Arial", 11, FontStyle.Regular);
            Brush firca = Brushes.Black;

            int x = 50;
            int y = 50;

            e.Graphics.DrawString("IT DONANIM ZİMMET TUTANAĞI", baslikFont, firca, 220, y);
            y += 40;
            e.Graphics.DrawLine(Pens.Black, x, y, 750, y);
            y += 35;

            e.Graphics.DrawString("Personel Adı Soyadı : " + seciliPersonel, altBaslikFont, firca, x, y);
            y += 35;

            e.Graphics.DrawString("Aşağıda bilgileri yer alan donanım(lar), belirtilen personele eksiksiz ve", icerikFont, firca, x, y); y += 22;
            e.Graphics.DrawString("çalışır durumda teslim edilmiştir.", icerikFont, firca, x, y);
            y += 45;

            e.Graphics.DrawString("Zimmetli Cihaz", altBaslikFont, firca, x, y);
            e.Graphics.DrawString("Zimmet Tarihi", altBaslikFont, firca, 500, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Gray, x, y, 750, y);
            y += 15;

            foreach (DataRow satir in yazdirilacakZimmetler.Rows)
            {
                string cihaz = satir["CihazBilgisi"].ToString();
                string tarih = Convert.ToDateTime(satir["ZimmetTarihi"]).ToString("dd.MM.yyyy HH:mm");

                e.Graphics.DrawString("- " + cihaz, icerikFont, firca, x, y);
                e.Graphics.DrawString(tarih, icerikFont, firca, 500, y);
                y += 30;
            }

            y += 60;

            e.Graphics.DrawString("TESLİM EDEN (IT DEPARTMANI)", altBaslikFont, firca, 50, y);
            e.Graphics.DrawString("TESLİM ALAN (PERSONEL)", altBaslikFont, firca, 450, y);
            y += 40;
            e.Graphics.DrawString("Ad Soyad : ....................................", icerikFont, firca, 50, y);
            e.Graphics.DrawString("Ad Soyad : " + seciliPersonel, icerikFont, firca, 450, y);
            y += 40;
            e.Graphics.DrawString("İmza       : ", icerikFont, firca, 50, y);
            e.Graphics.DrawString("İmza       : ", icerikFont, firca, 450, y);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen tutanak yazdırmak için 'Personel Seç' kutusundan bir personel seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            seciliPersonel = comboBox1.Text;
            yazdirilacakZimmetler.Clear();

            SqlDataAdapter da = new SqlDataAdapter("SELECT CihazBilgisi, ZimmetTarihi FROM Zimmetler WHERE PersonelAdSoyad = @p1", baglanti);
            da.SelectCommand.Parameters.AddWithValue("@p1", seciliPersonel);
            da.Fill(yazdirilacakZimmetler);

            if (yazdirilacakZimmetler.Rows.Count == 0)
            {
                MessageBox.Show(seciliPersonel + " adına kayıtlı aktif bir zimmet bulunmamaktadır!", "Zimmet Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            PrintPreviewDialog onizleme = new PrintPreviewDialog();
            onizleme.Document = printDocument1;
            onizleme.WindowState = FormWindowState.Maximized;
            onizleme.ShowDialog();
        }
    }
}