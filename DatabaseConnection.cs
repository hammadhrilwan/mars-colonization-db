using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MarsColonization
{
    public class DatabaseConnection
    {
        private static string connectionString = @"Data Source=DESKTOP-C2RO4PK;Initial Catalog=MarsColonizationDB;Integrated Security=True;Encrypt=False";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
