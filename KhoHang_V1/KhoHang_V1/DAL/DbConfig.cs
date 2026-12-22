using System;
using System.Configuration;
using System.Data.SqlClient;

namespace KhoHang_V1.DAL
{
    public static class DbConfig
    {
        public const string ConnectionStringName = "WMS_Project";
        public const int DefaultCommandTimeoutSeconds = 15;

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
                if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
                {
                    throw new InvalidOperationException(
                        $"Missing connection string '{ConnectionStringName}' in App.config.");
                }
                return settings.ConnectionString;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
