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
    public class InstCollectionManager
    {
        private static readonly HttpClient client = new HttpClient();
        IConfiguration configuration;



        public InstCollectionManager(IConfiguration iConfig)
        {
            configuration = iConfig;
        }

        public InstCollectionResponse AddInstCollection(InstCollectionRequest _instCollectionRequest)
        {

            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/InstallmentCollection";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            InstCollectionResponse response = GlobalMethods.InvokePostHttpClient<InstCollectionResponse, InstCollectionRequest>(_instCollectionRequest, collGetUrl);
            //var content = new FormUrlEncodedContent(values);
            //var response = client.PostAsync(collGetUrl, content);
            //ReceiptResponse response1 = response.Content.ReadAsStringAsync();
            return response;

        }
        public InstCollectionResponse AddTopup(TopupRequest _topupRequest)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Topup";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            InstCollectionResponse response = GlobalMethods.InvokePostHttpClient<InstCollectionResponse, TopupRequest>(_topupRequest, collGetUrl);
            //var content = new FormUrlEncodedContent(values);
            //var response = client.PostAsync(collGetUrl, content);
            //ReceiptResponse response1 = response.Content.ReadAsStringAsync();
            return response;           
        }
        public InstCollectionResponse AddLoanConfirmation(LoanConfirmationRequest _loanConfirmationRequest)
        {

            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            InstCollectionResponse response = GlobalMethods.InvokePostHttpClient<InstCollectionResponse, LoanConfirmationRequest>(_loanConfirmationRequest, collGetUrl);
            //var content = new FormUrlEncodedContent(values);
            //var response = client.PostAsync(collGetUrl, content);
            //ReceiptResponse response1 = response.Content.ReadAsStringAsync();
            return response;
        }
    }
}
