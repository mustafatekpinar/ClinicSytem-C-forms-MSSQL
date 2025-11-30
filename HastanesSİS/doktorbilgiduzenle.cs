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
    public partial class doktorbilgiduzenle : Form
    {
        public doktorbilgiduzenle()
        {
            InitializeComponent();
        }
        veritabani baglan = new veritabani();
        public string dTCNO;
        private void doktorbilgiduzenle_Load(object sender, EventArgs e)
        {
            msktckn.Text = dTCNO;

            SqlCommand bgkmt = new SqlCommand("Select * From Doktor where DoktorTC=@d1",baglan.veri());
            bgkmt.Parameters.AddWithValue("@d1", msktckn.Text);
            SqlDataReader sdr = bgkmt.ExecuteReader();
            while (sdr.Read())
            {
                txtad.Text = sdr[1].ToString();
                txtsoyad.Text = sdr[2].ToString();
                cmbbolum.Text = sdr[3].ToString();
                
                txtsifre.Text = sdr[5].ToString();
            }
            baglan.veri().Close();
        }
        
        private void btnguncelle_Click(object sender, EventArgs e)
        {
            SqlCommand gkmt = new SqlCommand("Update Doktor set DoktorAd=@d1,DoktorSoyAd=@d2,DoktorBranş=@d3,DoktorSifre=@d4 where DoktorTC=@d5",baglan.veri());
            gkmt.Parameters.AddWithValue("@d1",txtad.Text);
            gkmt.Parameters.AddWithValue("@d2",txtsoyad.Text);
            gkmt.Parameters.AddWithValue("@d3",cmbbolum.Text);
            gkmt.Parameters.AddWithValue("@d4",txtsifre.Text);
            gkmt.Parameters.AddWithValue("@d5",msktckn.Text);
            gkmt.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Bilgileriniz Güncellendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
