using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ITDonanimVeArizaTakip
{
    public partial class AnaMenu : Form
    {
        public AnaMenu()
        {
            InitializeComponent();
        }

        private void AnaMenu_Load(object sender, EventArgs e)
        {
            // Program ilk açıldığında boş ekran gelmemesi için doğrudan Özet Ekranını yükler
            FormGetir(new OzetEkrani());
        }

        private void FormGetir(Form frm)
        {
            pnlAnaIcerik.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            pnlAnaIcerik.Controls.Add(frm);
            frm.Show();
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            FormGetir(new ArizaTakipEkrani());
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            FormGetir(new DonanimYonetimi());
        }

        private void guna2Button3_Click_1(object sender, EventArgs e)
        {
            FormGetir(new ZimmetIslemleri());
        }

        private void guna2Panel1_DoubleClick(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void pnlAnaIcerik_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            FormGetir(new OzetEkrani());
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            FormGetir(new LogEkrani());
        }
    }
}