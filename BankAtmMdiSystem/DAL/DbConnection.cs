using System.Configuration;
using System.Data.SqlClient;

namespace BankAtmMdiSystem.DAL
{
    public class DbConnection
    {
        private static readonly string _connStr =
            ConfigurationManager.ConnectionStrings["BankAtmDBConn"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connStr);
        }
    }
}
