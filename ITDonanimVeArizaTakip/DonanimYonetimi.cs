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

namespace ITDonanimVeArizaTakip
{
    public partial class DonanimYonetimi : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-QD70PR5\SQLEXPRESS01;Initial Catalog=IT_DonanimDB;Integrated Security=True");
        int secilenID = 0;

        public DonanimYonetimi()
        {
            InitializeComponent();
            // Satırın neresine tıklarsan tıkla kutuların dolması için CellClick olayını bağlıyoruz
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        void KayitlariListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Cihazlar", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        void KutulariTemizle()
        {
            secilenID = 0;
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = -1;
        }

        private void DonanimYonetimi_Load(object sender, EventArgs e)
        {
            KayitlariListele();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text) || string.IsNullOrWhiteSpace(textBox3.Text))
                {
                    MessageBox.Show("Lütfen en azından Cihaz Adı, Marka ve Model alanlarını doldurun.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();
                SqlCommand komut = new SqlCommand("INSERT INTO Cihazlar (CihazAdi, Marka, Model, SeriNo, ZimmetDurumu) VALUES (@p1, @p2, @p3, @p4, @p5)", baglanti);
                komut.Parameters.AddWithValue("@p1", textBox1.Text);
                komut.Parameters.AddWithValue("@p2", textBox2.Text);
                komut.Parameters.AddWithValue("@p3", textBox3.Text);
                komut.Parameters.AddWithValue("@p4", textBox4.Text);
                komut.Parameters.AddWithValue("@p5", comboBox1.Text);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Cihaz başarıyla sisteme eklendi!", "Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                KayitlariListele();
                KutulariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıt sırasında bir hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (secilenID == 0)
                {
                    MessageBox.Show("Lütfen güncellemek için önce tablodan bir cihaz satırına tıklayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();
                SqlCommand komut = new SqlCommand("UPDATE Cihazlar SET CihazAdi=@p1, Marka=@p2, Model=@p3, SeriNo=@p4, ZimmetDurumu=@p5 WHERE ID=@p6", baglanti);
                komut.Parameters.AddWithValue("@p1", textBox1.Text);
                komut.Parameters.AddWithValue("@p2", textBox2.Text);
                komut.Parameters.AddWithValue("@p3", textBox3.Text);
                komut.Parameters.AddWithValue("@p4", textBox4.Text);
                komut.Parameters.AddWithValue("@p5", comboBox1.Text);
                komut.Parameters.AddWithValue("@p6", secilenID);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Cihaz bilgileri başarıyla güncellendi!", "Güncelleme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                KayitlariListele();
                KutulariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Güncelleme sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (secilenID == 0)
                {
                    MessageBox.Show("Lütfen silmek için önce tablodan bir cihaz satırına tıklayın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                baglanti.Open();
                SqlCommand komut = new SqlCommand("DELETE FROM Cihazlar WHERE ID=@p1", baglanti);
                komut.Parameters.AddWithValue("@p1", secilenID);
                komut.ExecuteNonQuery();
                baglanti.Close();

                MessageBox.Show("Cihaz sistemden kalıcı olarak silindi!", "Silme Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                KayitlariListele();
                KutulariTemizle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Silme sırasında hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (baglanti.State == ConnectionState.Open) baglanti.Close();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];
                secilenID = Convert.ToInt32(satir.Cells[0].Value);
                textBox1.Text = satir.Cells[1].Value?.ToString() ?? "";
                textBox2.Text = satir.Cells[2].Value?.ToString() ?? "";
                textBox3.Text = satir.Cells[3].Value?.ToString() ?? "";
                textBox4.Text = satir.Cells[4].Value?.ToString() ?? "";
                comboBox1.Text = satir.Cells[5].Value?.ToString() ?? "";
            }
        }

        // Tasarım dosyasının hata vermemesi için boş bırakıyoruz
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;
            if (dt != null)
            {
                string aranan = txtArama.Text.Trim().Replace("'", "''");
                dt.DefaultView.RowFilter = string.Format("Marka LIKE '%{0}%' OR Model LIKE '%{0}%' OR SeriNo LIKE '%{0}%'", aranan);
            }
        }
    }
}