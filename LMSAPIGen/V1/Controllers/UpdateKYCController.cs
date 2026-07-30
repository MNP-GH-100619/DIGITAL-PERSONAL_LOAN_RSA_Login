using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/UpdateKYC")]
    public class UpdateKYCController : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("UpdateCustomerKycDtls")]
        public ActionResult<UpdateKYCResponse> UpdateCustomerKycDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/UpdateKYC/UpdateCustomerKycDtls";
                // UpdateKYCResponse response = generalUtility.InvokePostHttpClient<UpdateKYCResponse, UpdateKYCRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("KYCReport")]
        public ActionResult<KYCReportResponse> GetReportsUser1([FromQuery]KYCReportRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Fromdate1 = generalUtility.DecryptPassword(Request. Fromdate);
                string Status1 = generalUtility.DecryptPassword(Request. Status);
                string Todate1 = generalUtility.DecryptPassword(Request. Todate);

                string Uri = appConfiguration.BaseUrlGen + "v1/UpdateKYC/KYCReport?Fromdate=" + Fromdate1 + "&Todate=" + Todate1 + "&Status=" + Convert.ToInt32(Status1) + "";
                //  KYCReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<KYCReportResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("KYCReportPhoto")]
        public ActionResult<KYCReportPhotoResponse> GetReports([FromQuery]KycReportPhotoRequest Request)
        {
            if (ModelState.IsValid)
            {
                string CUST_ID1 = generalUtility.DecryptPassword(Request. CUST_ID);
                string Uri = appConfiguration.BaseUrlGen + "v1/UpdateKYC/KYCReportPhoto?CUST_ID=" + CUST_ID1 + "";
                //KYCReportPhotoResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<KYCReportPhotoResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("THIRDPARTYPLDATA")]
        public ActionResult<ThirdPartyInfoResponse> Getdata()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/UpdateKYC/ThridPartyPLINFO";
                // ThirdPartyInfoResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ThirdPartyInfoResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
