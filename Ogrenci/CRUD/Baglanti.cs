using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Ogrenci.CRUD
{
    public class Baglanti
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection("Server= localhost\\SQLEXPRESS; Database=OgrenciDB; Trusted_Connection=True;");
        }
    }
}
