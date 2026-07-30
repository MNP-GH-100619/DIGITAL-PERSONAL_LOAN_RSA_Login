using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Response;
using Microsoft.Extensions.Configuration;
using LMSAPIGen.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPIGen.V1.Models.Request;
using System.Net.Http;
using GlobalLibrary;
namespace LMSAPIGen.V1.BLL
{
    public class WhatsappManager
    {
        private static readonly HttpClient client = new HttpClient();
        IConfiguration configuration;



        public WhatsappManager(IConfiguration iConfig)
        {
            configuration = iConfig;
        }
       
        public WhatsappResponse GetCustDetails(string custID)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Whatsapp/getCustDetails?custID='" + custID + "'";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            WhatsappResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<WhatsappResponse>(collGetUrl);

            return response;

        }
        public InstCollectionResponse AddWhatsappDtl(WhatsappRequest _whatsappRequest)
        {

            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Whatsapp";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            InstCollectionResponse response = GlobalMethods.InvokePostHttpClient<InstCollectionResponse, WhatsappRequest>(_whatsappRequest, collGetUrl);
            //var content = new FormUrlEncodedContent(values);
            //var response = client.PostAsync(collGetUrl, content);
            //ReceiptResponse response1 = response.Content.ReadAsStringAsync();
            return response;
     
        }      
    }
}
