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
    public partial class sekretergiris : Form
    {
        public sekretergiris()
        {
            InitializeComponent();
        }
        veritabani baglan=new veritabani();
        

        private void sekretergiris_Load(object sender, EventArgs e)
        {

        }

        private void btngiris_Click(object sender, EventArgs e)
        {
            
            SqlCommand kmt = new SqlCommand("Select * From sekreter where sekretertc=@d1 and sekretersifre=@d2",baglan.veri());
            kmt.Parameters.AddWithValue("@d1",msktc.Text);
            kmt.Parameters.AddWithValue("@d2",txtsifre.Text);
            SqlDataReader sdr=kmt.ExecuteReader();
            if (sdr.Read())
            {
                sekreterislem si=new sekreterislem();
                si.stc=msktc.Text;
                si.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("TCNO veya Şifreniz yanlış","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            baglan.veri().Close();

        }
    }
}
