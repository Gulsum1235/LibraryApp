using System.Configuration;
using System.Data.SqlClient;

namespace LibraryApp.DataAccess
{
    public static class DbConnectionHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["LibraryDB"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}
