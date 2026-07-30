using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LMSAPIGen.V1.Controllers
{
    [Route("api/v1/PayUIntegrationAPI")]
    [ApiController]
    public class PayUIntegrationController: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();


        [HttpPost("PayUTransactionRequest")]
        public ActionResult<PayUTransactionResponse> Post([FromBody]PayUTransactionRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.payuurl + "/_payment";
                string contents = JsonConvert.SerializeObject(Request);
                var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(contents);

                StringBuilder sb = new StringBuilder();
                foreach (KeyValuePair<string, string> kvp in dict)
                {
                    if (!string.IsNullOrEmpty(kvp.Key) && !string.IsNullOrEmpty(kvp.Value))
                    {
                        if (sb.Length > 0) sb.Append('&');
                        sb.Append(HttpUtility.UrlEncode(kvp.Key));
                        sb.Append('=');
                        sb.Append(HttpUtility.UrlEncode(kvp.Value));
                    }
                }
                var postDataString = sb.ToString();
                //PayUTransactionResponse response = generalUtility.InvokePostHttpClientFormEncoded<PayUTransactionResponse>(postDataString, Uri);
                var response = generalUtility.InvokePostHttpClientFormEncoded(postDataString, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost("PayUTransactionRequest")]
        //public ActionResult<PayUTransactionResponse> Post([FromBody]PayUTransactionRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        HttpResponseMessage _response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
        //        string Uri = appConfiguration.payuurl + "/_payment";
        //        MemoryStream memoryStream = new MemoryStream();
        //        var form = new MultipartFormDataContent();
        //        var response="";
        //        //string contents = JsonConvert.SerializeObject(Request);
        //        //var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(contents);

        //        //StringBuilder sb = new StringBuilder();
        //        //foreach (KeyValuePair<string, string> kvp in dict)
        //        //{
        //        //    if (!string.IsNullOrEmpty(kvp.Key) && !string.IsNullOrEmpty(kvp.Value))
        //        //    {
        //        //        if (sb.Length > 0) sb.Append('&');
        //        //        sb.Append(HttpUtility.UrlEncode(kvp.Key));
        //        //        sb.Append('=');
        //        //        sb.Append(HttpUtility.UrlEncode(kvp.Value));
        //        //    }
        //        //}
        //        //    using (var httpClient = new HttpClient())
        //        //    {

        //        //        var requestContent = new FormUrlEncodedContent(new[]
        //        // {
        //        //    new KeyValuePair<string, string>("key", "isy3yU"),
        //        //    new KeyValuePair<string, string>("txnid", "PHj6FJ5sBYX2Uh"),
        //        //    new KeyValuePair<string, string>("amount", "1.00"),
        //        //    new KeyValuePair<string, string>("productinfo", "iPhone"),
        //        //    new KeyValuePair<string, string>("firstname", "Vinay"),
        //        //    new KeyValuePair<string, string>("email", "vinay@gmail.com"),
        //        //    new KeyValuePair<string, string>("phone", "9876543210"),
        //        //    new KeyValuePair<string, string>("surl", ""),
        //        //    new KeyValuePair<string, string>("furl", ""),
        //        //    new KeyValuePair<string, string>("hash", "")

        //        //});
        //        //       response = httpClient.PostAsync(Uri, requestContent).Result.ToString();
        //        //       // var responseContent = response.Content.ReadAsStringAsync();
        //        //        //_response = JsonConvert.DeserializeObject<PayUTransactionResponse>(responseContent);
        //        //        //content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
        //        //        //content.Headers.ContentType.CharSet = "UTF-8";
        //        //        //httpClient.DefaultRequestHeaders.ExpectContinue = false;
        //        //        //HttpResponseMessage response = httpClient.PostAsync(new Uri(Uri, content);

        //        //    }
        //        //HttpClient client = new HttpClient();

        //        //HttpContent content = new FormUrlEncodedContent(
        //        //    new List<KeyValuePair<"key", "isy3yU">>()
        //        //    );

        //        //content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
        //        //content.Headers.ContentType.CharSet = "UTF-8";
        //        //client.DefaultRequestHeaders.ExpectContinue = false;
        //        //HttpResponseMessage response = await client.PostAsync(new Uri(https://some url...), content);
        //        //return Ok(response);
        //        //var data = new[]
        //        //            var formContent = new FormUrlEncodedContent(new[]
        //        //{
        //        //    new KeyValuePair<string, string>("key", "isy3yU"),
        //        //                new KeyValuePair<string, string>("txnid", "PHj6FJ5sBYX2Uh"),
        //        //                new KeyValuePair<string, string>("amount", "1.00"),
        //        //                new KeyValuePair<string, string>("productinfo", "iPhone"),
        //        //                new KeyValuePair<string, string>("firstname", "Vinay"),
        //        //                new KeyValuePair<string, string>("email", "vinay@gmail.com"),
        //        //                new KeyValuePair<string, string>("phone", "9876543210"),
        //        //                new KeyValuePair<string, string>("surl", ""),
        //        //                new KeyValuePair<string, string>("furl", ""),
        //        //                new KeyValuePair<string, string>("hash", "")
        //        //});
        //        //            //HttpResponseMessage response1=client.PostAsync(Uri, new FormUrlEncodedContent(data)).GetAwaiter().GetResult();
        //        //            var response1 = client.PostAsync(Uri.ToString(), formContent);
        //        //var stringContent = response1..ReadAsStringAsync();

        //        HttpClient client = HeadersForAccessTokenGenerate();
        //        string body = "key=isy3yU&txnid=PHj6FJ5sBYX2Uh&amount=1&productinfo=iPhone&firstname=Vinay&email=vinay@gmail.com&phone=9876543210&surl=&furl=&hash=d8314ae3c85b793f6179408d20e891d49f05a6323e34c0f81227206e3587dd9c2cc384ebd1d81adda5c4388e8b1acbf2a553a35c4dfb65f33e7c5cf5794088f6";
        //        client.BaseAddress = new Uri(Uri);
        //        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, client.BaseAddress);
        //        request.Content = new StringContent(body,
        //                                            Encoding.UTF8,
        //                                            "application/x-www-form-urlencoded");//CONTENT-TYPE header

        //        List<KeyValuePair<string, string>> postData = new List<KeyValuePair<string, string>>();

        //        postData.Add(new KeyValuePair<string, string>("key", "isy3yU"));
        //        postData.Add(new KeyValuePair<string, string>("txnid", "PHj6FJ5sBYX2Uh"));
        //        postData.Add(new KeyValuePair<string, string>("amount", "1"));
        //        postData.Add(new KeyValuePair<string, string>("productinfo", "iPhone"));
        //        postData.Add(new KeyValuePair<string, string>("firstname", "Vinay"));
        //        postData.Add(new KeyValuePair<string, string>("email", "vinay@gmail.com"));
        //        postData.Add(new KeyValuePair<string, string>("phone", "9876543210"));
        //        postData.Add(new KeyValuePair<string, string>("surl", ""));
        //        postData.Add(new KeyValuePair<string, string>("furl", ""));
        //        postData.Add(new KeyValuePair<string, string>("hash", "d8314ae3c85b793f6179408d20e891d49f05a6323e34c0f81227206e3587dd9c2cc384ebd1d81adda5c4388e8b1acbf2a553a35c4dfb65f33e7c5cf5794088f6"));

        //        request.Content = new FormUrlEncodedContent(postData);
        //        HttpResponseMessage tokenResponse = client.PostAsync(Uri, new FormUrlEncodedContent(postData)).Result;
        //        string responseBody = tokenResponse.Content.ReadAsStringAsync().Result;
        //        //var token = tokenResponse.Content.ReadAsStringAsync().Result;
        //        // token = tokenResponse.Content.ReadAsAsync<AccessTokenResponse>(new[] { new JsonMediaTypeFormatter() });
        //        return Ok(responseBody);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    //if (ModelState.IsValid)
        //    //{
        //    //    string Uri = appConfiguration.payuurl + "/_payment";
        //    //    string contents = JsonConvert.SerializeObject(Request);
        //    //    var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(contents);

        //    //    StringBuilder sb = new StringBuilder();
        //    //    foreach (KeyValuePair<string, string> kvp in dict)
        //    //    {
        //    //        if (!string.IsNullOrEmpty(kvp.Key) && !string.IsNullOrEmpty(kvp.Value))
        //    //        {
        //    //            if (sb.Length > 0) sb.Append('&');
        //    //            sb.Append(HttpUtility.UrlEncode(kvp.Key));
        //    //            sb.Append('=');
        //    //            sb.Append(HttpUtility.UrlEncode(kvp.Value));
        //    //        }
        //    //    }
        //    //    var postDataString = sb.ToString();
        //    //    //PayUTransactionResponse response = generalUtility.InvokePostHttpClientFormEncoded<PayUTransactionResponse>(postDataString, Uri);
        //    //    var response = generalUtility.InvokePostHttpClientFormEncoded(postDataString, Uri);
        //    //    return Ok(response);
        //    //}
        //    //else
        //    //{
        //    //    return BadRequest(ModelState);
        //    //}
        //}
        //private HttpClient HeadersForAccessTokenGenerate()
        //{
        //    HttpClientHandler handler = new HttpClientHandler() { UseDefaultCredentials = false };
        //    HttpClient client = new HttpClient(handler);
        //    try
        //    {
        //       // client.BaseAddress = new Uri(baseUrl);
        //        client.DefaultRequestHeaders.Accept.Clear();
        //        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
        //        //client.DefaultRequestHeaders.Add("apikey", apikey);
        //        //client.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(
        //        //         System.Text.ASCIIEncoding.ASCII.GetBytes(
        //        //            $"{clientId}:{clientSecret}")));
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //    return client;
        //}


        [HttpPost("PayUPaymentStatusVerification")]
        public ActionResult<PayUPaymentStatusVerificationResponse> PayUPaymentStatusVerification([FromBody]PayUPaymentStatusVerificationRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.payuurl + "/merchant/postservice?form=2";
                string contents = JsonConvert.SerializeObject(Request);
                var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(contents);

                StringBuilder sb = new StringBuilder();
                foreach (KeyValuePair<string, string> kvp in dict)
                {
                    if (!string.IsNullOrEmpty(kvp.Key) && !string.IsNullOrEmpty(kvp.Value))
                    {
                        if (sb.Length > 0) sb.Append('&');
                        sb.Append(HttpUtility.UrlEncode(kvp.Key));
                        sb.Append('=');
                        sb.Append(HttpUtility.UrlEncode(kvp.Value));
                    }
                }
                var postDataString = sb.ToString();
                 //PayUPaymentStatusVerificationResponse response = generalUtility.InvokePostHttpFormEncodedWithResp<PayUPaymentStatusVerificationResponse>(postDataString, Uri);
                var response = generalUtility.InvokePostHttpClientFormEncoded(postDataString, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
    
}
