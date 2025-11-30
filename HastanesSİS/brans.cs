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
    public partial class brans : Form
    {
        public brans()
        {
            InitializeComponent();
        }
        veritabani baglan=new veritabani();
        private void brans_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter("Select * From bolumler ",baglan.veri());
            sda.Fill(dt);
            dataGridView1.DataSource=dt;
            baglan.veri().Close();
            btazele();
        }
        void btazele()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter("Select * From bolumler ", baglan.veri());
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void btnekle_Click(object sender, EventArgs e)
        {
            SqlCommand kmt = new SqlCommand("insert into bolumler (Bölümadi) values (@d1)",baglan.veri());
            kmt.Parameters.AddWithValue("@d1", txtbolumad.Text);
            kmt.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Bölüm eklendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);          
            btazele();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int aktar = dataGridView1.SelectedCells[0].RowIndex;
            txtbolumid.Text = dataGridView1.Rows[aktar].Cells[0].Value.ToString();
            txtbolumad.Text = dataGridView1.Rows[aktar].Cells[1].Value.ToString();
        }

        private void btnsil_Click(object sender, EventArgs e)
        {
            SqlCommand skmt = new SqlCommand("Delete From bolumler where Bölümid=@d1",baglan.veri());
            skmt.Parameters.AddWithValue("@d1", txtbolumid.Text);
            skmt.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Bölüm Kaldırıldı", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btazele();
        }

        private void btnguncelle_Click(object sender, EventArgs e)
        {
            SqlCommand gkmt = new SqlCommand("update bolumler set Bölümadi=@d1 where Bölümid=@d2",baglan.veri());
            gkmt.Parameters.AddWithValue("@d1", txtbolumad.Text);
            gkmt.Parameters.AddWithValue("@d2", txtbolumid.Text);
            gkmt.ExecuteNonQuery();
            baglan.veri().Close();
            MessageBox.Show("Bölüm Güncellendi", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btazele();
        }
    }
}
