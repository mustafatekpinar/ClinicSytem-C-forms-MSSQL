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
    public partial class yenikayit : Form
    {
        public yenikayit()
        {
            InitializeComponent();
        }
        veritabani baglan= new veritabani();
        private void btnyenikayıt_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("insert into hasta (Hasta_Adi,Hasta_Soyad,Hasta_TCKN,Hasta_Tel,Hasta_sifre,Hasta_cinsiyet) values (@d1,@d2,@d3,@d4,@d5,@d6)", baglan.veri());
            kmt.Parameters.AddWithValue("@d1", txtad.Text);
            kmt.Parameters.AddWithValue("@d2", txtsoyad.Text);
            kmt.Parameters.AddWithValue("@d3", msktc.Text);
            kmt.Parameters.AddWithValue("@d4", msktel.Text);
            kmt.Parameters.AddWithValue("@d5", txtsifre.Text);
            kmt.Parameters.AddWithValue("@d6", cmbcinsiyet.Text);
            kmt.ExecuteNonQuery();
            baglan.veri() .Close();
            MessageBox.Show ("Kaydınız tamamlanmıştır. Hoşgeldiniz"+txtad.Text,"Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information); 
        }

        private void yenikayit_Load(object sender, EventArgs e)
        {

        }
    }
}
