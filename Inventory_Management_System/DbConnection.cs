using Microsoft.Data.SqlClient;

namespace Inventory_Management_System
{
    public static class DbConnection
    {
        // Added TrustServerCertificate=True; right at the end!
        private static string connectionString = @"Data Source=DESKTOP-10AUGS1\SQLEXPRESS;Initial Catalog=InventoryDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}