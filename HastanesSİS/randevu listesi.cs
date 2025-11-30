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
    public partial class randevu_listesi : Form
    {
        public randevu_listesi()
        {
            InitializeComponent();
        }
        veritabani baglan= new veritabani();
        private void randevu_listesi_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter("Select * From Randevular",baglan.veri());
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            baglan.veri().Close();
        }
        
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
             
        }
        void tazele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter("Select * From Randevular", baglan.veri());
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
            baglan.veri().Close();
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            tazele();
        }
    }
}
