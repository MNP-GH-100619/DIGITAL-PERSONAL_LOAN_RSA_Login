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
    public class InstallmentScheduleManager
    {
        private static readonly HttpClient client = new HttpClient();
        IConfiguration configuration;



        public InstallmentScheduleManager(IConfiguration iConfig)
        {
            configuration = iConfig;
        }

        public InstallmentScheduleResponse GetInstallmentSchedule(InstallmentScheduleRequest _installmentScheduleRequest)
        {
            string baseUrl = configuration.GetSection("ServiceUrlSettings").GetSection("baseUrl").Value;
            string generalUrl = $"lmspersonal/api/v1/InstallmentSchedule/getInstallmentSchedule?ROI=" + _installmentScheduleRequest.ROI + "&LOAN_AMT=" + _installmentScheduleRequest.LOAN_AMT + "&SCHEME_ID=" + _installmentScheduleRequest.SCHEME_ID + "&TENURE_DTLS='" + _installmentScheduleRequest.TENURE_DTLS + "'&TENURE=" + _installmentScheduleRequest.TENURE + "";
            string Url = baseUrl + generalUrl;
            var collGetUrl = Url.ToString();
            InstallmentScheduleResponse response = GlobalMethods.InvokeGetHttpClientWithoutRequest<InstallmentScheduleResponse>(collGetUrl);

            return response;
        }
      
    }
}
