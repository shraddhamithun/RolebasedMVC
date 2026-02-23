using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;


namespace RoleBasedJwt3TierMVC.Helpers
{
    public static class DbHelper
    {
        public static string ConnectionString =
            "Server=(localdb)\\MSSQLLocalDB;Database=RoleBasedJwtMvcApp;Trusted_Connection=True;TrustServerCertificate=True;";
        private static IConfiguration _config;

        public static void SetConfig(IConfiguration config)
        {
            _config = config;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                _config.GetConnectionString("DefaultConnection"));
        }
    }
}
