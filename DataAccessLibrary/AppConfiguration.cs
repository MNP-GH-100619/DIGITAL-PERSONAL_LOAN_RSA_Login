using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DataAccessLibrary
{
    class AppConfiguration
    {
        public static string baseUrlNach;
        public static string authToken;
        public readonly string _connectionString = string.Empty;
       
        public AppConfiguration()
        {
            PasswordSecurity passwordSecurity = new PasswordSecurity();
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
            _connectionString = root.GetSection("ConnectionString").GetSection("DataConnection").Value + passwordSecurity.Decrypt(root.GetSection("ConnectionString").GetSection("Password").Value);
          

            // var appSetting = root.GetSection("ApplicationSettings");
        }
        public string ConnectionString
        {
            get => _connectionString;
        }
        public string getBaseUrlNAch
        {
            get => baseUrlNach;
        }
        public string getAuthToken
        {
            get => authToken;
        }
       

    }
}
