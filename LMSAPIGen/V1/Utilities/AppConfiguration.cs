using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace LMSAPIGen.V1.Utilities
{
  class AppConfiguration
    {
        public readonly string _BaseUrlGen = string.Empty;

        public readonly string _BaseUrlGencustomer = string.Empty;
        public static string karzakey;
        public static string karzaurl;
        public static string karzakey1;
        public static string karzaurl1;
        public readonly string _saarthiapiurl = string.Empty;
        public readonly string _signzyapiurl = string.Empty;
        public readonly string _signzyuploadapiurl = string.Empty;
        public static string _mafillogurl;
        public readonly string _payuurl = string.Empty;
        public static string digigokey1;
        public static string digigokey2;
        public static string digigourl;


        public AppConfiguration()
        {
            var configurationBuilder = new ConfigurationBuilder();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);

            var root = configurationBuilder.Build();
            _BaseUrlGen = root.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            _BaseUrlGencustomer = root.GetSection("ServiceUrlSettings").GetSection("baseUrlCustomer").Value;
            karzakey = root.GetSection("KarzaApiSettings").GetSection("karza_api_key").Value;
            karzaurl = root.GetSection("KarzaApiSettings").GetSection("karzaurl").Value;
            karzakey1 = root.GetSection("KarzaApiSettings").GetSection("karza_api_key1").Value;
            karzaurl1 = root.GetSection("KarzaApiSettings").GetSection("karzaurl1").Value;

            _saarthiapiurl = root.GetSection("SaarthiApiSettings").GetSection("baseUrl").Value;
            _signzyapiurl = root.GetSection("SignzyApiSettings").GetSection("baseUrl").Value;
            _signzyuploadapiurl = root.GetSection("SignzyApiSettings").GetSection("UploadUrl").Value;
            _mafillogurl = root.GetSection("ServiceUrlSettings").GetSection("mafillogurl").Value;
            digigokey1 = root.GetSection("digigoApiSettings").GetSection("Client%20Id").Value;
            digigokey2 = root.GetSection("digigoApiSettings").GetSection("Client%20Secret").Value;
            digigourl = root.GetSection("digigoApiSettings").GetSection("digiourl").Value;
            // _mafillogurl = root.GetSection("ServiceUrlSettings").GetSection("mafillogurl").Value;
            //_payuurl = root.GetSection("PayUSettings").GetSection("baseUrl").Value;
            //_mogodbname= root.GetSection("MySettings").GetSection("MongoDBName").Value;
            //_password = root.GetSection("MySettings").GetSection("Password").Value;
            //var appSetting = root.GetSection("ApplicationSettings");
        }
        public string BaseUrlGen
        {
            get => _BaseUrlGen;
        }
        public string BaseUrlGencustomer
        {
            get => _BaseUrlGencustomer;
        }
        public string getKarzakey
        {
            get => karzakey;
        }
        public string getKarzaurl
        {
            get => karzaurl;
        }
        public string getKarzakey1
        {
            get => karzakey1;
        }
        public string getKarzaurl1
        {
            get => karzaurl1;
        }
        public string saarthiapiurl
        {
            get => _saarthiapiurl;
        }
        public string signzyapiurl
        {
            get => _signzyapiurl;
        }
        public string signzyuploadapiurl
        {
            get => _signzyuploadapiurl;
        }
        public string Mafillogurl
        {
            get => _mafillogurl;
        }
        public string payuurl
        {
            get => _payuurl;
        }
        public string getdigigokey1
        {
            get => digigokey1;
        }
        public string getdigigokey2
        {
            get => digigokey2;
        }
        public string getdigigourl
        {
            get => digigourl;
        }

        //public string MongoDBName
        //{
        //    get => _mogodbname;
        //}
        //public string Password
        //{
        //    get => _password;
        //}
    }
}
