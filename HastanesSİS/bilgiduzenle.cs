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
    public partial class bilgiduzenle : Form
    {
        public bilgiduzenle()
        {
            InitializeComponent();
        }
        public string Tcno;
        veritabani baglan=new veritabani();
        private void bilgiduzenle_Load(object sender, EventArgs e)
        {
            msktc.Text = Tcno;
            SqlCommand kmt1 = new SqlCommand("Select * from hasta where Hasta_TCKN=@d1",baglan.veri());
            kmt1.Parameters.AddWithValue("@d1",msktc.Text);
            SqlDataReader sdr=kmt1.ExecuteReader();
            while (sdr.Read())
            {
                txtad.Text = sdr[1].ToString();
                txtsoyad.Text = sdr[2].ToString();               
                msktel.Text = sdr[4].ToString();
                txtsifre.Text = sdr[5].ToString();
                cmbcinsiyet.Text = sdr[6].ToString();
            }
            baglan.veri().Close();

        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            SqlCommand kmt2 = new SqlCommand("UPDATE hasta set Hasta_Adi=@d1,Hasta_Soyad@d2,Hasta_Tel@d3,Hasta_sifre@d4,Hasta_cinsiyet=@d5 where Hasta_TCKN=@d6", baglan.veri());
            kmt2.Parameters.AddWithValue("@d1",txtad.Text);
            kmt2.Parameters.AddWithValue("@d2",txtsoyad.Text);
            kmt2.Parameters.AddWithValue("@d3",msktel.Text);
            kmt2.Parameters.AddWithValue("@d4",txtsifre.Text);
            kmt2.Parameters.AddWithValue("@d5",cmbcinsiyet.Text);
            kmt2.Parameters.AddWithValue("@d6",msktc.Text);
            kmt2.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Bilgiler Göncellendi","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Warning);

        }
    }
}
