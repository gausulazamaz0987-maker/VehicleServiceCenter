using System.Data.SqlClient;

namespace VehicleServiceCenter.Database
{
    public static class DbConnection
    {
        private static readonly string connString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=VehicleServiceCenterDB;Integrated Security=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connString);
        }
    }
}
