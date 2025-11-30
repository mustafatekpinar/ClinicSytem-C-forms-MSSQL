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
namespace HastanesSİS
{
    public partial class doktorislem : Form
    {
        public doktorislem()
        {
            InitializeComponent();
        }
        veritabani baglan = new veritabani();
        public string dTC;
        private void doktorislem_Load(object sender, EventArgs e)
        {
            lblDtc.Text = dTC;

            // Doktor Ad Soyad
            SqlCommand kmt = new SqlCommand("Select DoktorAd,DoktorSoyAd From Doktor where DoktorTC=@d1",baglan.veri());
            kmt.Parameters.AddWithValue("@d1", lblDtc.Text);
            SqlDataReader sdr = kmt.ExecuteReader();
            while (sdr.Read())
            {
                lbladsoyad.Text = sdr[0] + " " + sdr[1].ToString();
            }
            baglan.veri().Close();

            // Doktora ait randevular
            DataTable dtr = new DataTable();
            SqlDataAdapter sdar = new SqlDataAdapter("Select * From Randevular where Doktor='"+lbladsoyad.Text+"'",baglan.veri());
            sdar.Fill(dtr);
            dataGridView1.DataSource = dtr;

        }
        

        private void btnbilgiduzenle_Click(object sender, EventArgs e)
        {
            doktorbilgiduzenle dbd = new doktorbilgiduzenle();
            dbd.dTCNO = lblDtc.Text;
            dbd.Show();
        }

        private void btnduyuru_Click(object sender, EventArgs e)
        {
            duyurular d = new duyurular();
            d.Show();
        }

        private void btncikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secili = dataGridView1.SelectedCells[0].RowIndex;
            rchsikayet.Text = dataGridView1.Rows[secili].Cells[7].Value.ToString();
        }
    }
}
