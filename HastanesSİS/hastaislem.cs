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
using System.Data.Common;

namespace HastanesSİS
{
    public partial class hastaislem : Form
    {
        public hastaislem()
        {
            InitializeComponent();
        }
        veritabani baglan=new veritabani();
        public string tc;
        private void hastaislem_Load(object sender, EventArgs e)
        {
            //Ad Soyad
            lbltc.Text = tc;

            SqlCommand kmt=new SqlCommand("Select Hasta_Adi,Hasta_Soyad From hasta where Hasta_TCKN=@d1",baglan.veri());
            kmt.Parameters.AddWithValue("@d1",lbltc.Text);
            SqlDataReader dr=kmt.ExecuteReader();
            while (dr.Read())
            {
                lbladsoyad.Text = dr[0]+" "+dr[1];

            }
            baglan.veri().Close();

            //Randevu Geçmişi
            DataTable dt = new DataTable();
            SqlDataAdapter ad = new SqlDataAdapter("Select * From Randevular where HastaTC="+tc,baglan.veri());
            ad.Fill(dt);
            dataGridView1.DataSource = dt;
            baglan.veri().Close();
            

            //Branş alma
            SqlCommand kmt2 = new SqlCommand("Select BölümAdi From bolumler",baglan.veri());
            SqlDataReader dr2 = kmt2.ExecuteReader();
            while (dr2.Read())
            {
                cmbbolum.Items.Add(dr2[0]);
            }
            baglan.veri().Close();

        }

        private void cmbbolum_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbdoktor.Items.Clear();
            SqlCommand kmt3 = new SqlCommand("Select DoktorAd,DoktorSoyAd From Doktor where DoktorBranş=@d1",baglan.veri());
            kmt3.Parameters.AddWithValue("@d1", cmbbolum.Text);
            SqlDataReader dr3=kmt3.ExecuteReader();
            while (dr3.Read())
            {
                cmbdoktor.Items.Add(dr3[0]+" "+ dr3[1]);
            }
        }

        private void cmbdoktor_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt2= new DataTable();
            SqlDataAdapter ad2 = new SqlDataAdapter("Select* From Randevular where Brans='"+cmbbolum.Text+"'"+"and Doktor='"+cmbdoktor.Text+"' and Durum=0",baglan.veri());
            ad2.Fill(dt2);
            dataGridView2.DataSource = dt2;
            //rtazele();
            baglan.veri().Close();

        }
        void gecmisrandevu() //tekrar bakılabilir!!!!!
        {
            DataTable dt = new DataTable();
            SqlDataAdapter ad = new SqlDataAdapter("Select * From Randevular where HastaTC='" + tc + "'"+ "and Durum=1", baglan.veri());
            ad.Fill(dt);
            dataGridView1.DataSource = dt;
            baglan.veri().Close();
        }
        void randevutazele()
        {
            DataTable dt2 = new DataTable();
            SqlDataAdapter ad2 = new SqlDataAdapter("Select* From Randevular where Brans='" + cmbbolum.Text + "'" + "and Doktor='" + cmbdoktor.Text + "' and Durum=0", baglan.veri());
            ad2.Fill(dt2);
            dataGridView2.DataSource = dt2;
            //rtazele();
            baglan.veri().Close();
        }

        private void lnkbilgiduzenle_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            bilgiduzenle bd=new bilgiduzenle();
            bd.Tcno = lbltc.Text;            
            bd.Show();

        }
        void rtazele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select Tarih,Saat,Brans,Doktor From Randevular", baglan.veri());
            da.Fill(dt);
            dataGridView2.DataSource = dt;
        }
        private void btnrandevual_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("Update Randevular set Durum=1,HastaTC=@d1,Hastasikayet=@d2 where RandevuID=@d3",baglan.veri());
            kmt.Parameters.AddWithValue("@d1", lbltc.Text);
            kmt.Parameters.AddWithValue("@d2", rchsikayet.Text);
            kmt.Parameters.AddWithValue("@d3", txtid.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Randevu Alındı","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
            baglan.veri().Close();
            randevutazele();
            gecmisrandevu();
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int aktar = dataGridView2.SelectedCells[0].RowIndex;
            txtid.Text = dataGridView2.Rows[aktar].Cells[0].Value.ToString();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

    }
}
