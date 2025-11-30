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
    public partial class hastagiris : Form
    {
        public hastagiris()
        {
            InitializeComponent();
        }
        veritabani baglan=new veritabani(); 
        private void lnkyenikayit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            yenikayit yk=new yenikayit();
            yk.Show();
        }

        private void btngiris_Click(object sender, EventArgs e)
        {
            SqlCommand kmt=new SqlCommand("Select * From hasta Where Hasta_TCKN=@p1 and Hasta_sifre=@p2",baglan.veri());
            kmt.Parameters.AddWithValue("@p1", msktc.Text);
            kmt.Parameters.AddWithValue("@p2", txtsifre.Text);
            SqlDataReader dr=kmt.ExecuteReader();
            if (dr.Read())
            {
                hastaislem hi=new hastaislem();
                hi.tc = msktc.Text;
                hi.Show();
                this.Hide();   
            }
            else
            {
                MessageBox.Show("Hatalı TCKN veya şifre ");
            }
        }

        private void hastagiris_Load(object sender, EventArgs e)
        {

        }
    }
}
