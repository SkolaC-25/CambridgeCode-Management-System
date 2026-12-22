using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace CambridgeCode.Data
{
    internal class DatabaseConnection
    {
        private static readonly string connectionString =
           ConfigurationManager
           .ConnectionStrings["CMTConnection"]
           .ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
