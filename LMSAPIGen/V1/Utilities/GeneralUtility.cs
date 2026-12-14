using DataAccessLibrary;
using LMSAPIGen.V1.Models.Response;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Http.Internal;
//using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Utilities
{
    public class GeneralUtility
    {
        public T InvokePostHttpClient<T, F>(F obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }
        public EncryptedResponse InvokePostHttp1(string obj, string url, string token)
        {
            DbConnectionHandler1 objDbConnectionHandler = new DbConnectionHandler1();
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();


            string[] value = token.Split("QCMkJV4mKg");
            token = value[0] + value[2];

            if (value[1] == null || value[1] == "")
            {
                return nwresponse;
            }

            //string query = "select count(*) from tbl_key_updation where key='"+value[1]+"' and token='"+ token+"'";

            //int count=objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler1.SQLMode.Query, null);
            //if (count > 0)
            //{

            //    query = "select round((SYSDATE - t.updtd_time) * 24 * 60) from tbl_key_updation t where key='" + value[1] + "' and token='" + token + "'";
            //    int count1 = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler1.SQLMode.Query, null);

            //    if (count1 <= 10)
            //    {


            string contents = DecryptPassword1(obj, value[1]);

            var jsonResponse = string.Empty;
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();

                    if (jsonResponse.Contains("ORA-"))
                    {
                        string error = objDbConnectionHandler.InsertErrorLog("LMS", contents, jsonResponse, null);

                        JObject jsonObject = JObject.Parse(jsonResponse);

                        string newKeyValue = "Internal Server Error";
                        jsonObject["status"]["message"] = newKeyValue;

                        string updatedJsonString = jsonObject.ToString();

                        string ob = EncryptPassword1(updatedJsonString, value[1]);

                        var MyString = ob;
                        var first = MyString.Substring(0, (int)(MyString.Length / 2));
                        var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                        var result = first + value[1] + last;

                        nwresponse.message = result;


                    }
                    else
                    {
                        string ob = EncryptPassword1(jsonResponse.ToString(), value[1]);

                        var MyString = ob;
                        var first = MyString.Substring(0, (int)(MyString.Length / 2));
                        var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                        var result = first + value[1] + last;

                        nwresponse.message = result;
                    }
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                }

            }
            //    }
            //    else
            //    {


            //        //string ob = EncryptPassword1(error, value[1]);
            //        nwresponse.message = "UnAuthorized";

            //    }
            //}
            //else
            //{

            //    nwresponse.message= "UnAuthorized";

            //}

            return nwresponse;
        }
        public string DecryptPassword1(string EncryptedText, string key)
        {

            string ret = string.Empty;
            //string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            if (EncryptedText == null)
            {
                return EncryptedText;
            }
            else
            {
                var encrypted = Convert.FromBase64String(EncryptedText);
                var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
                return decriptedFromJavascript;
            }

        }
        public EncryptedResponse InvokePostHttp2(string obj, string url, string token)
        {
            //DbConnectionHandler1 objDbConnectionHandler = new DbConnectionHandler1();
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (token == null || token == "")
            {
                nwresponse.message = "UnAuthorized";
                return nwresponse;
            }
            string orgtoken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJodHRwOi8vc2NoZW1hcy54bWxzb2FwLm9yZy93cy8yMDA1LzA1L2lkZW50aXR5L2NsYWltcy9uYW1lIjoiMCwnMzUxODg4JywwNzQ3OSIsImlzcyI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTAwMCIsImF1ZCI6Imh0dHA6Ly9sb2NhbGhvc3Q6NTAwMCJ9.whOx0wZgxFwmeR__rkiG6PQF2fXkAwr2S2dUGxWL9sg";
            string[] value = token.Split("QCMkJV4mKg");
            token = value[0] + value[2];

            if (value[1] == null || value[1] == "")
            {
                nwresponse.message = "UnAuthorized";
                return nwresponse;
            }
            if (token != orgtoken || token == null || token == "")
            {
                nwresponse.message = "UnAuthorized";
                return nwresponse;
            }
            string contents = DecryptPassword1(obj, value[1]);

            var jsonResponse = string.Empty;
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();

                    if (jsonResponse.Contains("ORA-"))
                    {
                        // string error = objDbConnectionHandler.InsertErrorLog("LMS", contents, jsonResponse, null);

                        JObject jsonObject = JObject.Parse(jsonResponse);

                        string newKeyValue = "Internal Server Error";
                        jsonObject["status"]["message"] = newKeyValue;

                        string updatedJsonString = jsonObject.ToString();

                        string ob = EncryptPassword1(updatedJsonString, value[1]);

                        var MyString = ob;
                        var first = MyString.Substring(0, (int)(MyString.Length / 2));
                        var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                        var result = first + value[1] + last;

                        nwresponse.message = result;


                    }
                    else
                    {
                        string ob = EncryptPassword1(jsonResponse.ToString(), value[1]);

                        var MyString = ob;
                        var first = MyString.Substring(0, (int)(MyString.Length / 2));
                        var last = MyString.Substring((int)(MyString.Length / 2), (int)(MyString.Length / 2));
                        var result = first + value[1] + last;

                        nwresponse.message = result;
                    }
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                }

            }
            return nwresponse;
        }
        public string EncryptPassword1(string EncryptedText, string key)
        {

            string ret = string.Empty;
            //string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            var decriptedFromJavascript = EncryptStringToBytes(EncryptedText, keybytes, iv);
            return ret = Convert.ToBase64String(decriptedFromJavascript);


        }
        public async Task<T> InvokePostHttpClientasyc<T, F>(F obj, string url, string authToken = null)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }
            return await Task.FromResult<T>((T)ob);
        }
        public string DecryptPassword(string EncryptedText)
        {

            string ret = string.Empty;
            string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            if (EncryptedText == null)
            {
                return EncryptedText;
            }
            else
            {
                var encrypted = Convert.FromBase64String(EncryptedText);
                var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
                return decriptedFromJavascript;
            }

        }
        private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.  
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }

            // Declare the string used to hold  
            // the decrypted text.  
            string plaintext = null;

            // Create an RijndaelManaged object  
            // with the specified key and IV.  
            using (var rijAlg = new RijndaelManaged())
            {
                //Settings  
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);

                try
                {
                    // Create the streams used for decryption.  
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {

                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream  
                                // and place them in a string.  
                                plaintext = srDecrypt.ReadToEnd();

                            }

                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }

            return plaintext;
        }
        //public string DecryptPassword(string EncryptedText)
        //{

        //    string ret = string.Empty;
        //    string key = "7x%D*G-KaPdSgV$@";
        //    var keybytes = Encoding.UTF8.GetBytes(key);
        //    var iv = Encoding.UTF8.GetBytes(key);
        //    if (EncryptedText == null)
        //    {
        //        return EncryptedText;
        //    }
        //    else
        //    {
        //        var encrypted = Convert.FromBase64String(EncryptedText);
        //        var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
        //        return decriptedFromJavascript;
        //    }

        //}

        public T InvokePostHttpClientWithoutRequest<T>(string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };

            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, null).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }
        public EncryptedResponse InvokePostHttp(string obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();


            //string[] value = token.Split("MQ==");



            string contents = DecryptPassword(obj);
            //string contents = JsonConvert.SerializeObject(obj);
            // string contents = DecryptPassword(input);
            var jsonResponse = string.Empty;
            // Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();


                    string ob = EncryptPassword(jsonResponse.ToString());

                    nwresponse.message = ob;

                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);


                }

            }

            return nwresponse;
        }


        public async Task<TResponse> InvokePostHttpmod<TResponse, TRequest>(TRequest requestData, string uri)
        {
            var httpClient = new HttpClient();
            try
            {
                string jsonRequest = JsonConvert.SerializeObject(requestData);
                var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await httpClient.PostAsync(uri, content);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<TResponse>(jsonResponse);
            }
            catch (Exception ex)
            {
                throw new ApplicationException($"Error calling POST {uri}: {ex.Message}", ex);
            }
        }


        public string EncryptPassword(string EncryptedText)
        {

            string ret = string.Empty;
            string key = "7x%D*G-KaPdSgV$@";
            var keybytes = Encoding.UTF8.GetBytes(key);
            var iv = Encoding.UTF8.GetBytes(key);
            var decriptedFromJavascript = EncryptStringToBytes(EncryptedText, keybytes, iv);
            return ret = Convert.ToBase64String(decriptedFromJavascript);


        }
        private static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            // Check arguments.  
            if (plainText == null || plainText.Length <= 0)
            {
                throw new ArgumentNullException("plainText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            byte[] encrypted;
            // Create a RijndaelManaged object  
            // with the specified key and IV.  
            using (var rijAlg = new RijndaelManaged())
            {
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                var encryptor = rijAlg.CreateEncryptor(rijAlg.Key, rijAlg.IV);

                // Create the streams used for encryption.  
                using (var msEncrypt = new MemoryStream())
                {
                    using (var csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.  
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }
            }
            // Return the encrypted bytes from the memory stream.  
            return encrypted;
        }
        public EncryptedResponse EncryptedDtl(string url)
        {
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            EncryptedResponse nwresponse = new EncryptedResponse();
            var jsonResponse = string.Empty;
            var ob = string.Empty;
            Object ob1 = new object();
            using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
            {

                response = httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    //ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                    //string ob1 = EncryptPassword(ob.ToString()); ob
                    ob = EncryptPassword(jsonResponse.ToString());
                    nwresponse.message = ob;

                }

            }
            return nwresponse;
        }

        public string BuildACEOnPremiseRequestUrl(string ip, string port, string url = "")
        {
            string urlFormat = "http://{0}:{1}";
            string requestUrl = "";
            if (!string.IsNullOrEmpty(url))
            {
                requestUrl = url;
            }
            else if (!string.IsNullOrEmpty(ip) && string.IsNullOrEmpty(port))
            {
                requestUrl = ip;
            }
            else
            {
                requestUrl = string.Format(urlFormat, ip, port);
            }
            return requestUrl;
        }


        public T InvokeGetHttpClientWithoutRequest<T>(string url, string authToken)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };

            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
            {
                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                response = httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }

        private static void AddHeaders(HttpRequestHeaders httpRequestHeaders, bool isPostOperation = false, string sampleUserContext = "")
        {
            httpRequestHeaders.Accept.Clear();
            //string sampleUserContext = string.Empty;
            httpRequestHeaders.Add("Authorization", sampleUserContext);
            if (isPostOperation)
                httpRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        //public GeneralGetResponse GeneralGet(string optFlag, long firmID, long branchId, string itemID, string pledgeNo, string barCode, string parameter, string fromDate, string toDate, string authToken = null)
        //{
        //    GeneralGetResponse obj = new GeneralGetResponse();
        //    try
        //    {
        //        string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
        //        string generalUrl = $"/glgeneralAPI/api/v1/general?optFlag={optFlag}&firmID={firmID}&bracnchID={branchId}&itemID={itemID}&pledgeNo={pledgeNo}&barCode={barCode}&parameter={parameter}&fromDate={fromDate}&toDate={toDate}";
        //        string Url = baseUrl + generalUrl;
        //        var generalGetUrl = Url.ToString();
        //        obj = GlobalMethods.InvokeGetHttpClientWithoutRequest<GeneralGetResponse>(generalGetUrl, authToken);
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //    return obj;

        //}

        public Tuple<T, string> InvokePostHttpClientKarza<T, F>(F obj, string url)
        {
            AppConfiguration appcon_obj = new AppConfiguration();
            string baseUrl = appcon_obj.getKarzaurl;
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            try
            {
                using (var httpClient = new HttpClient())
                {

                    httpClient.DefaultRequestHeaders.Add("x-karza-key", appcon_obj.getKarzakey);
                    httpClient.Timeout = TimeSpan.FromMinutes(60);
                    response = httpClient.PostAsync(baseUrl + url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                        return Tuple.Create((T)ob, jsonResponse);
                        //return (T)ob;
                    }
                    else
                    {
                        T Obj = Activator.CreateInstance<T>();
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        return Tuple.Create((T)ob, jsonResponse);
                        //return (T)ob;
                    }


                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public Tuple<T, string> InvokePostHttpClientKarza1<T, F>(F obj, string url)
        {
            AppConfiguration appcon_obj = new AppConfiguration();
            string baseUrl = appcon_obj.getKarzaurl1;
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            try
            {
                using (var httpClient = new HttpClient())
                {

                    httpClient.DefaultRequestHeaders.Add("x-karza-key", appcon_obj.getKarzakey1);
                    httpClient.Timeout = TimeSpan.FromMinutes(60);
                    response = httpClient.PostAsync(baseUrl + url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                        return Tuple.Create((T)ob, jsonResponse);
                        //return (T)ob;
                    }
                    else
                    {
                        T Obj = Activator.CreateInstance<T>();
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        return Tuple.Create((T)ob, jsonResponse);
                        //return (T)ob;
                    }


                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public T InvokePostHttpClientSaarthiAPI<T, F>(F obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                AddHeaders(httpClient.DefaultRequestHeaders);
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }
        public T InvokePostHttpClienttoken<T, F>(F obj, string url, string authToken = null)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }
        public string InvokePostHttpClientFormEncoded/*<T>*/(string obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            //string contents = JsonConvert.SerializeObject(obj);
            string contents = obj;
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/x-www-form-urlencoded")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = /*JsonConvert.DeserializeObject<T>(*/jsonResponse/*)*/;

                }

            }

            // return (T)ob;
            return jsonResponse;
        }
        public T InvokePostHttpFormEncodedWithResp<T>(string obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            //string contents = JsonConvert.SerializeObject(obj);
            string contents = obj;
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
            // return jsonResponse;
        }
        //public Tuple<T, string> InvokePostHttpClientSaarthiAPI<T, F>(F obj, string url)
        //{
        //    AppConfiguration appcon_obj = new AppConfiguration();
        //    //string baseUrl = appcon_obj.getKarzaurl;
        //    HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
        //    string contents = JsonConvert.SerializeObject(obj);
        //    var jsonResponse = string.Empty;
        //    Object ob = new object();
        //    try
        //    {
        //        using (var httpClient = new HttpClient())
        //        {
        //            AddHeaders(httpClient.DefaultRequestHeaders);                    
        //            httpClient.Timeout = TimeSpan.FromMinutes(60);
        //            response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
        //            if (response.IsSuccessStatusCode)
        //            {
        //                jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
        //                ob = JsonConvert.DeserializeObject<T>(jsonResponse);
        //                return Tuple.Create((T)ob, jsonResponse);
        //                //return (T)ob;
        //            }
        //            else
        //            {
        //                T Obj = Activator.CreateInstance<T>();
        //                jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
        //                return Tuple.Create((T)ob, jsonResponse);
        //                //return (T)ob;
        //            }


        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //}
        public Tuple<T, string> InvokePostHttpClientdigigo<T, F>(F obj, string url, string authToken = null)
        {
            AppConfiguration appcon_obj = new AppConfiguration();
            string baseUrl = appcon_obj.getdigigourl;
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            try
            {
                using (var httpClient = new HttpClient())
                {
                    string credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{appcon_obj.getdigigokey1}:{appcon_obj.getdigigokey2}"));
                    httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials);

                    // Set the timeout
                    httpClient.Timeout = TimeSpan.FromMinutes(60);

                    // Your request details
                    var content = new StringContent(contents, Encoding.UTF8, "application/json");
                    string urls = url;

                    // Send the POST request
                    response = httpClient.PostAsync(urls, content).Result;






                    if (response.IsSuccessStatusCode)
                    {
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                        return Tuple.Create((T)ob, jsonResponse);
                        //return (T)ob;
                    }
                    else
                    {
                        T Obj = Activator.CreateInstance<T>();
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        return Tuple.Create((T)ob, jsonResponse);
                        //return (T)ob;
                    }
                }




            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public T InvokeGetHttpClientWithoutRequestdigigo<T>(string url, string authToken)
        {
            AppConfiguration appcon_obj = new AppConfiguration();
            //  string baseUrl = appcon_obj.getdigigourl;

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };

            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient(new HttpClientHandler { UseDefaultCredentials = true }))
            {
                if (authToken != null)
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(authToken);
                }
                string base64Credentials = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{appcon_obj.getdigigokey1}:{appcon_obj.getdigigokey2}"));

                // Set the Authorization header with the Basic Authentication credentials
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", base64Credentials);

                // Send a GET request
                // response =  httpClient.GetAsync(url);
                response = httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }

        //New Changes  for GCM Algoritham




        private byte[] GetKeyBytes(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                throw new ArgumentException("Encryption key is empty.");

            byte[] keyBytes = Encoding.UTF8.GetBytes(key);

            // AES key must be 16, 24, or 32 bytes
            if (keyBytes.Length != 16 && keyBytes.Length != 24 && keyBytes.Length != 32)
                throw new ArgumentException("AES key must be 16, 24, or 32 bytes.");

            return keyBytes;
        }

        public string EncryptAesGcmWithBouncyCastle(string plainText)
        {
            if (plainText == null)
                return null;
            string key = "7x%D*G-KaPdSgV$@";

            byte[] keyBytes = GetKeyBytes(key);
            byte[] iv = new byte[12]; // standard GCM nonce size
            new SecureRandom().NextBytes(iv);

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            // 128-bit authentication tag, no AAD
            var cipher = new GcmBlockCipher(new AesEngine());
            var parameters = new AeadParameters(new KeyParameter(keyBytes), 128, iv, null);
            cipher.Init(true, parameters);

            byte[] cipherTextWithTag = new byte[cipher.GetOutputSize(plainBytes.Length)];
            int len = cipher.ProcessBytes(plainBytes, 0, plainBytes.Length, cipherTextWithTag, 0);
            len += cipher.DoFinal(cipherTextWithTag, len);

            if (len != cipherTextWithTag.Length)
            {
                Array.Resize(ref cipherTextWithTag, len);
            }

            // Android-compatible format: IV + ciphertext+tag
            byte[] combined = new byte[iv.Length + cipherTextWithTag.Length];
            Buffer.BlockCopy(iv, 0, combined, 0, iv.Length);
            Buffer.BlockCopy(cipherTextWithTag, 0, combined, iv.Length, cipherTextWithTag.Length);

            return Convert.ToBase64String(combined);
        }

        public string DecryptAesGcmWithBouncyCastle(string encryptedText)
        {
            if (encryptedText == null)
                return null;
            string key = "7x%D*G-KaPdSgV$@";
            byte[] keyBytes = GetKeyBytes(key);
            byte[] combined = Convert.FromBase64String(encryptedText);

            // minimum 12-byte IV + 16-byte tag
            if (combined.Length < 28)
                throw new ArgumentException("Invalid encrypted data.");

            byte[] iv = new byte[12];
            Buffer.BlockCopy(combined, 0, iv, 0, 12);

            byte[] cipherTextWithTag = new byte[combined.Length - 12];
            Buffer.BlockCopy(combined, 12, cipherTextWithTag, 0, cipherTextWithTag.Length);

            var cipher = new GcmBlockCipher(new AesEngine());
            var parameters = new AeadParameters(new KeyParameter(keyBytes), 128, iv, null);
            cipher.Init(false, parameters);

            byte[] plainBytes = new byte[cipher.GetOutputSize(cipherTextWithTag.Length)];
            int len = cipher.ProcessBytes(cipherTextWithTag, 0, cipherTextWithTag.Length, plainBytes, 0);
            len += cipher.DoFinal(plainBytes, len);

            if (len != plainBytes.Length)
            {
                Array.Resize(ref plainBytes, len);
            }

            return Encoding.UTF8.GetString(plainBytes);
        }





        //Ends Changes  for GCM Algoritham

    }
}
