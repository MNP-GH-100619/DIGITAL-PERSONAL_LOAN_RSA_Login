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
    public class DisbursementManager 
    {
        private static readonly HttpClient client = new HttpClient();
        IConfiguration configuration;



        public DisbursementManager(IConfiguration iConfig)
        {
            configuration = iConfig;
        }



        public CustomerDetailsResponse GetCustomerDetails(CustomerGetRequest _customerGetRequest)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getCustomerDetails?LOGIN_ID='" + _customerGetRequest.LOGIN_ID + "'";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            CustomerDetailsResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<CustomerDetailsResponse>(collGetUrl);

            return response;


        }
        public CollectionTypeResponse GetTypes(int typeID)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getTypes?typeID=" + typeID + "";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            CollectionTypeResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<CollectionTypeResponse>(collGetUrl);

            return response;
        }
        public CollectionTypeResponse GetCollectionType(int toMonth,int rowCount)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getCollectionType?toMonth=" + toMonth + "&rowCount=" + rowCount + "";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            CollectionTypeResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<CollectionTypeResponse>(collGetUrl);

            return response;
        }
        public LoanDetailsResponse GetLoanDetails(LoanGetDataRequest _loanGetDataRequest)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getLoanDetails?LOAN_ID=" + _loanGetDataRequest.LOAN_ID + "&TYPE_ID=" + _loanGetDataRequest.TYPE_ID + "";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            LoanDetailsResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<LoanDetailsResponse>(collGetUrl);

            return response;          
        }
        public SchemeDetailsResponse GetSchemeDetails(SchemeGetDataRequest _schemeGetDataRequest)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getSchemeDetails?CUST_ID='" + _schemeGetDataRequest.CUST_ID + "'&TYPE_ID=" + _schemeGetDataRequest.TYPE_ID + "";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            SchemeDetailsResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<SchemeDetailsResponse>(collGetUrl);

            return response;
        }
        public ApplicationDetailsResponse GetApplicationDetails(ApplicationDetailsGetRequest _applicationDetailsGetRequest)
        {

            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getApplicationDetails?SCHEME_DTLS='" + _applicationDetailsGetRequest.SCHEME_DTLS + "'&AMOUNT_REQ=" + _applicationDetailsGetRequest.AMOUNT_REQ + "&INTEREST_RATE=" + _applicationDetailsGetRequest.INTEREST_RATE + "&SCHEME_ID=" + _applicationDetailsGetRequest.SCHEME_ID + "&CUST_ID='" + _applicationDetailsGetRequest.CUST_ID + "'";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            ApplicationDetailsResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<ApplicationDetailsResponse>(collGetUrl);

            return response;
        }
        public BankDetailsResponse GetBankDetails(string custID)
        {

            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/Disbursement/getBankDetails?custID='" + custID + "'";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            BankDetailsResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<BankDetailsResponse>(collGetUrl);

            return response;
        }
    }
}
