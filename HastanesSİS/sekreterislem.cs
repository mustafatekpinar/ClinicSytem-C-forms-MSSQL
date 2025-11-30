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
    public partial class sekreterislem : Form
    {
        public sekreterislem()
        {
            InitializeComponent();
        }
        veritabani baglan = new veritabani();
        public string stc;
        private void sekreterislem_Load(object sender, EventArgs e)
        {
            //groupbox1
            lblsekretertc.Text = stc;

            SqlCommand kmt1 = new SqlCommand("Select sekreteradsoyad From sekreter where sekretertc=@d1",baglan.veri());
            kmt1.Parameters.AddWithValue("@d1", lblsekretertc.Text);
            SqlDataReader sdr1=kmt1.ExecuteReader();
            while (sdr1.Read())
            {
                lblsekadsoyad.Text = sdr1[0].ToString();
            }
            baglan.veri().Close();

            //groupbox4
            DataTable tb1 = new DataTable();
            SqlDataAdapter adp1 = new SqlDataAdapter("Select * From bolumler",baglan.veri());
            adp1.Fill(tb1);
            dataGridView1.DataSource = tb1;
            void gftazele()
            {
                DataTable dts = new DataTable();

                SqlDataAdapter sdrs = new SqlDataAdapter("Select DoktorAd,DoktorSoyAd,Doktorbranş From Doktor", baglan.veri());
                sdrs.Fill(dts);
                dataGridView2.DataSource = dts;
            }
            //groupbox5
            DataTable dt2 = new DataTable();

            SqlDataAdapter sdr2 = new SqlDataAdapter("Select DoktorAd,DoktorSoyAd,Doktorbranş From Doktor",baglan.veri());
            sdr2.Fill(dt2);
            dataGridView2.DataSource= dt2;
            baglan.veri().Close();  
            gftazele();

            //BranşÇekme
            SqlCommand kmtbrans = new SqlCommand("Select Bölümadi From bolumler",baglan.veri());
            SqlDataReader drb=kmtbrans.ExecuteReader();

            while (drb.Read())
            {
                cmbbolum.Items.Add(drb[0].ToString());
            }
            baglan.veri().Close();

            

            //randevu Çekme
            DataTable dtr = new DataTable();

            SqlDataAdapter sdrr = new SqlDataAdapter("Select * From Randevular", baglan.veri());
            sdrr.Fill(dtr);
            dataGridView3.DataSource = dtr;
            baglan.veri().Close();
            

        }
        

        private void btnkaydet_Click(object sender, EventArgs e)
        {
            SqlCommand kmt2 = new SqlCommand("Insert into Randevular (Tarih,Saat,Brans,Doktor) values(@d1,@d2,@d3,@d4)",baglan.veri());
            kmt2.Parameters.AddWithValue("@d1", msktarih.Text);
            kmt2.Parameters.AddWithValue("@d2", msksaat.Text);
            kmt2.Parameters.AddWithValue("@d3", cmbbolum.Text);
            kmt2.Parameters.AddWithValue("@d4", cmbdoktor.Text);
            kmt2.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Randevunuz Oluşturulmuştur");
            rtazele();

        }

        private void cmbdoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
           // Olmadı be böyle olmadı sevenin ahı yerde kalmadı:)
           //Çalışma alanı aynı zamanda yaşam alanıdır... 
        }

        private void cmbbolum_SelectedIndexChanged(object sender, EventArgs e)
        {
            //seçilen bölümün doktorlarını gösterir
            cmbdoktor.Items.Clear();

            SqlCommand kmtd = new SqlCommand("Select DoktorAd,DoktorSoyAd From Doktor where Doktorbranş=@d1", baglan.veri());
            kmtd.Parameters.AddWithValue("@d1", cmbbolum.Text);
            SqlDataReader sdrd = kmtd.ExecuteReader();
            while (sdrd.Read())
            {
                cmbdoktor.Items.Add(sdrd[0] + " " + sdrd[1].ToString());

            }
            baglan.veri().Close();
        }

        private void btnduyuruoluştuur_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("insert into Duyurular (Duyuru) values(@d1)",baglan.veri());
            kmt.Parameters.AddWithValue("@d1", rchduyuru.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Duyurunuz Oluşturuldu");
        }

        private void btndoktorpaneli_Click(object sender, EventArgs e)
        {
            doktorpaneli dbd=new doktorpaneli();
            dbd.Show();
            this.Hide();
        }

        private void btnbranspaneli_Click(object sender, EventArgs e)
        {
            brans b=new brans();
            b.Show();
            
        }

        private void btnrandevuliste_Click(object sender, EventArgs e)
        {
            randevu_listesi rl = new randevu_listesi();
            rl.Show();
        }

        private void dataGridView3_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int aktar = dataGridView3.SelectedCells[0].RowIndex;
            txtid.Text = dataGridView1.Rows[aktar].Cells[0].Value.ToString();
            msktarih.Text = dataGridView3.Rows[aktar].Cells[1].Value.ToString();
            msksaat.Text = dataGridView3.Rows[aktar].Cells[2].Value.ToString();
            cmbbolum.Text = dataGridView3.Rows[aktar].Cells[3].Value.ToString();
            cmbdoktor.Text = dataGridView3.Rows[aktar].Cells[4].Value.ToString();
            chkdurum.Text= dataGridView3.Rows[aktar].Cells[5].Value.ToString();
            msktc.Text = dataGridView3.Rows[aktar].Cells[6].Value.ToString();
        }
        void rtazele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter("Select * From Randevular", baglan.veri());
            sda.Fill(dt);
            dataGridView3.DataSource = dt;
            baglan.veri().Close();
        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("Update Randevular set Tarih=@d1,Saat=@d2,Brans=@d3,Doktor=@d4,Durum=@d5,HastaTC=@d6 where RandevuID=@d7", baglan.veri());
            kmt.Parameters.AddWithValue("@d7", txtid.Text);
            kmt.Parameters.AddWithValue("@d1", msktarih.Text);
            kmt.Parameters.AddWithValue("@d2", msksaat.Text);
            kmt.Parameters.AddWithValue("@d3", cmbbolum.Text);
            kmt.Parameters.AddWithValue("@d4", cmbdoktor.Text);
            kmt.Parameters.AddWithValue("@d5", chkdurum.Text);
            kmt.Parameters.AddWithValue("@d6", msktc.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            rtazele();
            MessageBox.Show("Randevu Güncellendi", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            duyurular dy=new duyurular();
            dy.Show();
        }
    }
}
