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
    [Route("api/v1/KARZAAPI")]
    public class ExternalController : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        //[HttpPost("ExternalAPI")]
        //public ActionResult<IActionResult> AddCustomerKycDtls([FromBody]ExternalRequest Request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = "v3/aadhaar-xml/otp";

                
                
        //        return Ok(Json(generalUtility.InvokePostHttpClientKarza<IActionResult, ExternalRequest>(Request, Uri)));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}


        [HttpPost("GETOTP")]
        public ActionResult<ExternalResponse> GETOTP([FromBody] ExternalRequest request)
        {
            string Uri = "v3/aadhaar-xml/otp";
            ExternalResponse response = new ExternalResponse();
            //response = InvokePostHttpClientKarza.getadharotp(request);
            var tuple = generalUtility.InvokePostHttpClientKarza<ExternalResponse, ExternalRequest>(request, Uri);
            response = tuple.Item1;
            return response;
        }
        [HttpPost("VERIFYOTP")]
        public ActionResult<ExternalResponse1> VERIFYOTP([FromBody] ExternalRequest1 request)
        {
            string Uri = "v3/aadhaar-xml/file";
            ExternalResponse1 response = new ExternalResponse1();
            //response = InvokePostHttpClientKarza.getadharotp(request);
            var tuple = generalUtility.InvokePostHttpClientKarza<ExternalResponse1, ExternalRequest1>(request, Uri);
            response = tuple.Item1;
            return response;
        }
        [HttpPost("VERIFYImage")]
        public ActionResult<ExternalResponse2> VERIFYImage([FromBody] ExternalRequest2 request)
        {
            string Uri = "v3/facesimilarity";
            ExternalResponse2 response = new ExternalResponse2();
            //response = InvokePostHttpClientKarza.getadharotp(request);
            var tuple = generalUtility.InvokePostHttpClientKarza<ExternalResponse2, ExternalRequest2>(request, Uri);
            response = tuple.Item1;
            return response;
        }
        [HttpPost("PANPROFILEDETAILED")]
        public ActionResult<ExternalResponse3> PanProfileDetailed([FromBody] ExternalRequest3 request)
        {
            string Uri = "v3/pan-profile";
            ExternalResponse3 response = new ExternalResponse3();
            //response = InvokePostHttpClientKarza.getadharotp(request);
            var tuple = generalUtility.InvokePostHttpClientKarza<ExternalResponse3, ExternalRequest3>(request, Uri);
            response = tuple.Item1;
            return response;
        }
        [HttpPost("NAMESIMILARITY")]
        public ActionResult<ExternalResponse4> NAMESIMILARITY([FromBody] ExternalRequest4 request)
        {
            string Uri = "v3/name";
            ExternalResponse4 response = new ExternalResponse4();
            //response = InvokePostHttpClientKarza.getadharotp(request);
            var tuple = generalUtility.InvokePostHttpClientKarza<ExternalResponse4, ExternalRequest4>(request, Uri);
            response = tuple.Item1;
            return response;
        }
        [HttpPost("OCRKYCPLUS")]
        public ActionResult<ExternalResponse6> OCR([FromBody] ExternalRequest5 request)
        {
            string Uri = "v3/ocr-plus/kyc";
            ExternalResponse6 response = new ExternalResponse6();
            //response = InvokePostHttpClientKarza.getadharotp(request);
            var tuple = generalUtility.InvokePostHttpClientKarza<ExternalResponse6, ExternalRequest5>(request, Uri);
            response = tuple.Item1;
            return response;
        }
        [HttpPost("KycConfirm")]
        public ActionResult<ExternalResponse0> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/KARZAAPI/KycConfirm";
                // ExternalResponse0 response = generalUtility.InvokePostHttpClient<ExternalResponse0, ExternalRequest0>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetKycDetails")]
        public ActionResult<ExternalKycResponse> GetKycDetails(KycDetailsrequest req)
        {
            if (ModelState.IsValid)
            {
                string fromdate1 = generalUtility.DecryptPassword(req. fromdate);
                string todate1 = generalUtility.DecryptPassword(req. todate);

                string Uri = appConfiguration.BaseUrlGen + "v1/KARZAAPI/GetKycDetails?fromdate=" + fromdate1 + "&todate=" + todate1 + "";
                // ExternalKycResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ExternalKycResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetKycImageDetails")]
        public ActionResult<ExternalKycResponse> GetKycImageDetails(kycimagerequest req)
        {
            if (ModelState.IsValid)
            {
                string customer_id1 = generalUtility.DecryptPassword(req. customer_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/KARZAAPI/GetKycImageDetails?customer_id=" + customer_id1+"";
                // ExternalKycImageResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ExternalKycImageResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetUpdatedKycDetails")]
        public ActionResult<ExternalKycReportResponse> GetUpdatedKycDetails(UpdatedKycDetailsrequest req)
        {
            if (ModelState.IsValid)
            {
                string fromdate1 = generalUtility.DecryptPassword(req. fromdate);
                string Status1 = generalUtility.DecryptPassword(req. Status);
                string todate1 = generalUtility.DecryptPassword(req. todate);

                string Uri = appConfiguration.BaseUrlGen + "v1/KARZAAPI/GetUpdatedKycDetails?fromdate="+fromdate1+"&todate="+todate1+"&status="+Status1+"";
                // ExternalKycReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ExternalKycReportResponse>(Uri, null);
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
