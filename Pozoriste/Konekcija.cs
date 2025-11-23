using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pozoriste
{
    class Konekcija
    {
        public SqlConnection KreirajKonekciju()
        {
            SqlConnectionStringBuilder conSb = new SqlConnectionStringBuilder
            {
                DataSource = @"KOLE\SQLEXPRESS",
                InitialCatalog = "Pozoriste",
                IntegratedSecurity = true
            };
            string kon = conSb.ToString();
            SqlConnection konekcija = new SqlConnection(kon);
            return konekcija;
        }
    }
}
