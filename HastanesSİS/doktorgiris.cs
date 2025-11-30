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
    public partial class doktorgiris : Form
    {
        public doktorgiris()
        {
            InitializeComponent();
        }
        veritabani baglan = new veritabani();
        private void doktorgiris_Load(object sender, EventArgs e)
        {
            
        }

        private void btngiris_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("Select * From Doktor where DoktorTC=@d1 and DoktorSifre=@d2", baglan.veri());
            kmt.Parameters.AddWithValue("@d1", msktc.Text);
            kmt.Parameters.AddWithValue("@d2", txtsifre.Text);
            SqlDataReader sdr = kmt.ExecuteReader();
            if (sdr.Read())
            {
                doktorislem di = new doktorislem();
                di.dTC = msktc.Text;
                di.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TC veya Şifrenizi hatalı girdiniz", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            baglan.veri().Close();
        }
    }
}
