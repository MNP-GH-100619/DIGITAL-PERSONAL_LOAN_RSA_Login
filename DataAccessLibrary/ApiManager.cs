using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DataAccessLibrary
{
    public class ApiManager
    {
        AppConfiguration appConfigManager;
        public ApiManager()
        {
            appConfigManager = new AppConfiguration();
        }

        public Tuple<T, string> InvokePostHttpClient<T, F>(F obj, string url)
        {
            string baseUrl = appConfigManager.getBaseUrlNAch;
            string Url = baseUrl + url;
            string authToken = appConfigManager.getAuthToken;

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            try
            {
                using (var httpClient = new HttpClient())
                {

                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {authToken}");

                    httpClient.Timeout = TimeSpan.FromMinutes(60);
                    response = httpClient.PostAsync(Url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                        return Tuple.Create((T)ob, jsonResponse);
                    }
                    else
                    {
                        T Obj = Activator.CreateInstance<T>();
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        return Tuple.Create(Obj, jsonResponse);
                    }


                }

            }
            catch (Exception)
            {
                T Obj = Activator.CreateInstance<T>();
                jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                return Tuple.Create((T)Obj, jsonResponse);
            }

        }
        public T InvokePostHttpClients<T, F>(F obj, string url)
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

        public Tuple<T, string> InvokePostHttpClientsss<T, F>(F obj, string url)
        {
            string baseUrl = url;
            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            var cts = new CancellationTokenSource();
            try
            {
                using (var httpClient = new HttpClient())
                {


                    httpClient.Timeout = TimeSpan.FromMinutes(10);

                    cts.CancelAfter(httpClient.Timeout);
                    //httpClient.Timeout = TimeSpan.FromSeconds(60);;
                    response = httpClient.PostAsync(baseUrl, new StringContent(contents, Encoding.UTF8, "application/json"), cts.Token).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        ob = JsonConvert.DeserializeObject<T>(jsonResponse);
                        return Tuple.Create((T)ob, jsonResponse);
                    }
                    else
                    {
                        T Obj = Activator.CreateInstance<T>();
                        jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                        return Tuple.Create(Obj, jsonResponse);
                    }


                }

            }
            catch (TaskCanceledException ex)
            {
                if (ex.CancellationToken == cts.Token)
                {
                    // a real cancellation, triggered by the caller
                }
                else
                {
                    // a web request timeout (possibly other things!?)
                }
                T Obj = Activator.CreateInstance<T>();
                jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                return Tuple.Create(Obj, jsonResponse);
            }
            catch (Exception ex)
            {
                T Obj = Activator.CreateInstance<T>();
                jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                return Tuple.Create(Obj, jsonResponse);
            }

        }

    }
}
   
