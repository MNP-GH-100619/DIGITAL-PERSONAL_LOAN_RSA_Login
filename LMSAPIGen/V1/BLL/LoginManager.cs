using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Response;
using Microsoft.Extensions.Configuration;
using LMSAPIGen.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPIGen.V1.Models.Request;
using System.Data;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using System.Net.Http;
using GlobalLibrary;
namespace LMSAPIGen.V1.BLL
{
    public class LoginManager
    {
        private static readonly HttpClient client = new HttpClient();
        IConfiguration configuration;



        public LoginManager(IConfiguration iConfig)
        {
            configuration = iConfig;
        }

        private static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException(nameof(plainText));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException("IV");
            using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
            {
                rijndaelManaged.Mode = CipherMode.CBC;
                rijndaelManaged.Padding = PaddingMode.PKCS7;
                rijndaelManaged.FeedbackSize = 128;
                rijndaelManaged.Key = key;
                rijndaelManaged.IV = iv;
                ICryptoTransform encryptor = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                            streamWriter.Write(plainText);
                        return memoryStream.ToArray();
                    }
                }
            }
        }


        public LoginResponse GetEncryptedData(LoginRequest _loginRequest)
        {

            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Login/getEncryptedData?ENCRYPTED_TEXT='" + _loginRequest.ENCRYPTED_TEXT + "'&ENCRYPTED_TEXT_PWD='" + _loginRequest.ENCRYPTED_TEXT_PWD + "'";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            LoginResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<LoginResponse>(collGetUrl);

            return response;
          
        }
      
    }
}
