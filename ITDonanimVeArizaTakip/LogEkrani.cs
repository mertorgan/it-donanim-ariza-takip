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
    public partial class LogEkrani : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=DESKTOP-QD70PR5\SQLEXPRESS01;Initial Catalog=IT_DonanimDB;Integrated Security=True");

        public LogEkrani()
        {
            InitializeComponent();
        }

        void LoglariListele()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT ID, PersonelAdSoyad AS [Personel], CihazBilgisi AS [Cihaz], IslemTuru AS [İşlem], IslemTarihi AS [Tarih] FROM ZimmetGecmisi ORDER BY ID DESC", baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LogEkrani_Load(object sender, EventArgs e)
        {
            LoglariListele();

            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 20, 35);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = (DataTable)dataGridView1.DataSource;
            if (dt != null)
            {
                string aranan = txtArama.Text.Trim().Replace("'", "''");
                dt.DefaultView.RowFilter = string.Format("Personel LIKE '%{0}%' OR Cihaz LIKE '%{0}%' OR İşlem LIKE '%{0}%'", aranan);
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font baslikFont = new Font("Arial", 15, FontStyle.Bold);
            Font altBaslikFont = new Font("Arial", 10, FontStyle.Bold);
            Font icerikFont = new Font("Arial", 9, FontStyle.Regular);
            Brush firca = Brushes.Black;

            int x = 40;
            int y = 50;

            e.Graphics.DrawString("IT DONANIM İŞLEM GEÇMİŞİ (LOG) RAPORU", baslikFont, firca, 180, y);
            y += 30;

            string filtreBilgisi = string.IsNullOrWhiteSpace(txtArama.Text) ? "Tümü" : txtArama.Text.Trim();
            e.Graphics.DrawString("Rapor Tarihi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm") + "   |   Filtre: " + filtreBilgisi, icerikFont, firca, x, y);
            y += 25;
            e.Graphics.DrawLine(Pens.Black, x, y, 790, y);
            y += 15;

            e.Graphics.DrawString("Personel", altBaslikFont, firca, 40, y);
            e.Graphics.DrawString("Cihaz", altBaslikFont, firca, 200, y);
            e.Graphics.DrawString("İşlem", altBaslikFont, firca, 500, y);
            e.Graphics.DrawString("Tarih", altBaslikFont, firca, 630, y);
            y += 22;
            e.Graphics.DrawLine(Pens.Gray, x, y, 790, y);
            y += 10;

            foreach (DataGridViewRow satir in dataGridView1.Rows)
            {
                if (satir.IsNewRow) continue;

                string personel = satir.Cells["Personel"].Value?.ToString() ?? "";
                string cihaz = satir.Cells["Cihaz"].Value?.ToString() ?? "";
                string islem = satir.Cells["İşlem"].Value?.ToString() ?? "";
                string tarih = satir.Cells["Tarih"].Value != null
                    ? Convert.ToDateTime(satir.Cells["Tarih"].Value).ToString("dd.MM.yyyy HH:mm")
                    : "";

                e.Graphics.DrawString(personel, icerikFont, firca, 40, y);
                e.Graphics.DrawString(cihaz, icerikFont, firca, 200, y);
                e.Graphics.DrawString(islem, icerikFont, firca, 500, y);
                e.Graphics.DrawString(tarih, icerikFont, firca, 630, y);
                y += 25;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0 || (dataGridView1.Rows.Count == 1 && dataGridView1.Rows[0].IsNewRow))
            {
                MessageBox.Show("Yazdırılacak işlem geçmişi bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintPreviewDialog onizleme = new PrintPreviewDialog();
            onizleme.Document = printDocument1;
            onizleme.WindowState = FormWindowState.Maximized;
            onizleme.ShowDialog();
        }
    }
}