using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace HastanesSİS
{
    internal class veritabani
    {
        public SqlConnection veri()
        {
            SqlConnection baglan = new SqlConnection("Data Source=ƧıМЧΑCı;Initial Catalog=HastaHane;Integrated Security=True");
            baglan.Open();
            return baglan;
        }
    }
}
