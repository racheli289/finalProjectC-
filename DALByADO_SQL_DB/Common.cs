using Microsoft.Extensions.Configuration;

namespace DALByADO_SQL_DB
{
    public class Common
    {
        private const string DefaultConnectionString =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=M:\!!מחשבים לא מתוגבר שנה ב\תלמידות\הני\c#\Yedidim_Solution\VolunteerDB.mdf;Integrated Security=True;Connect Timeout=30;TrustServerCertificate=True";

        public static string ConnectionString { get; }

        static Common()
        {
            string? connectionString = null;

            string[] searchPaths =
            {
                AppContext.BaseDirectory,
                Directory.GetCurrentDirectory()
            };

            foreach (string path in searchPaths.Distinct())
            {
                string settingsFile = Path.Combine(path, "appsettings.json");
                if (!File.Exists(settingsFile))
                    continue;

                var config = new ConfigurationBuilder()
                    .SetBasePath(path)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                    .Build();

                connectionString = config["ConnectionStrings:OfakimConStr"];
                if (!string.IsNullOrWhiteSpace(connectionString))
                    break;
            }

            ConnectionString = connectionString ?? DefaultConnectionString;
        }
    }
}
