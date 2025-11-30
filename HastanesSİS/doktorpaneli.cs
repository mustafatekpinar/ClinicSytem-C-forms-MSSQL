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
    public partial class doktorpaneli : Form
    {
        public doktorpaneli()
        {
            InitializeComponent();
        }
        veritabani baglan=new veritabani();
        private void doktorpaneli_Load(object sender, EventArgs e)
        {
            DataTable dt1 = new DataTable();

            SqlDataAdapter sdr1 = new SqlDataAdapter("Select * From Doktor", baglan.veri());
            sdr1.Fill(dt1);
            dataGridView1.DataSource = dt1;

            //BranşÇekme
            SqlCommand kmtbrans = new SqlCommand("Select Bölümadi From bolumler", baglan.veri());
            SqlDataReader drb = kmtbrans.ExecuteReader();

            while (drb.Read())
            {
                cmbbrans.Items.Add(drb[0].ToString());
            }
            baglan.veri().Close();
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("insert into Doktor (DoktorAd,DoktorSoyAd,Doktorbranş,DoktorTC,DoktorSifre) values (@d1,@d2,@d3,@d4,@d5)",baglan.veri());
            kmt.Parameters.AddWithValue("@d1", txtAd.Text);
            kmt.Parameters.AddWithValue("@d2",txtSoyad.Text);
            kmt.Parameters.AddWithValue("@d3",cmbbrans.Text);
            kmt.Parameters.AddWithValue("@d4", msktc.Text);
            kmt.Parameters.AddWithValue("@d5", txtsifre.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            tazele();
            txtAd.Clear();
            txtSoyad.Clear();
            msktc.Clear();
            txtsifre.Clear();
            MessageBox.Show("Ekleme Tamamlandı", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int aktar=dataGridView1.SelectedCells[0].RowIndex;
            txtAd.Text = dataGridView1.Rows[aktar].Cells[1].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[aktar].Cells[2].Value.ToString();
            txtSoyad.Text = dataGridView1.Rows[aktar].Cells[2].Value.ToString();
            cmbbrans.Text = dataGridView1.Rows[aktar].Cells[3].Value.ToString();
            msktc.Text = dataGridView1.Rows[aktar].Cells[4].Value.ToString();
            txtsifre.Text = dataGridView1.Rows[aktar].Cells[5].Value.ToString();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("Delete from Doktor where DoktorTC=@d1",baglan.veri());
            kmt.Parameters.AddWithValue("@d1", msktc.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            tazele();
            MessageBox.Show("Kayıt Silinmiştir", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information); 

        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("Update Doktor set DoktorAd=@d1,DoktorSoyAd=@d2,Doktorbranş=@d3,DoktorSifre=@d5 where DoktorTC=@d4", baglan.veri());
            kmt.Parameters.AddWithValue("@d1", txtAd.Text);
            kmt.Parameters.AddWithValue("@d2", txtSoyad.Text);
            kmt.Parameters.AddWithValue("@d3", cmbbrans.Text);
            kmt.Parameters.AddWithValue("@d4", msktc.Text);
            kmt.Parameters.AddWithValue("@d5", txtsifre.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            tazele();
            MessageBox.Show("Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            
        }
        void tazele()
        {
            DataTable dt1 = new DataTable();

            SqlDataAdapter sdr1 = new SqlDataAdapter("Select * From Doktor", baglan.veri());
            sdr1.Fill(dt1);
            dataGridView1.DataSource = dt1;
        }
    }
}
