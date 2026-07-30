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
    [Route("api/v1/OverSight")]
    public class OverSightController : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("GetDashboardDetails")]
        public ActionResult<GetDashboardDetailsResponse> GetDashboardDetails([FromQuery]GetDashboardDetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                string flag1 = generalUtility.DecryptPassword(request. flag);
                string FromDate1 = generalUtility.DecryptPassword(request. FromDate);

                string Uri = appConfiguration.BaseUrlGen + "v1/OverSight/GetDashboardDetails?Fromdate=" + FromDate1 + "&flag=" + Convert.ToInt32(flag1) + "";
                // GetDashboardDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDashboardDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDashboardDetailsByLoanNo")]
        public ActionResult<GetDashboardDetailsByLoanNoResponse> GetDashboardDetailsByLoanNo([FromQuery]GetDashboardDetailsByLoanNoRequest request)
        {
            if (ModelState.IsValid)
            {
                string loanno1 = generalUtility.DecryptPassword(request. loanno);
                string Uri = appConfiguration.BaseUrlGen + "v1/OverSight/GetDashboardDetailsByLoanNo?loanno=" + loanno1 + "";
                // GetDashboardDetailsByLoanNoResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDashboardDetailsByLoanNoResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateOverSightVerifyDtls")]
        public ActionResult<OverSightResponse> UpdateOverSightVerifyDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OverSight/UpdateOverSightVerifyDtls";
                // OverSightResponse response = generalUtility.InvokePostHttpClient<OverSightResponse, UpdateOverSightVerifyDtlsRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateOverSightDocuments")]
        public ActionResult<OverSightResponse> UpdateOverSightDocuments([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OverSight/UpdateOverSightDocuments";
                //OverSightResponse response = generalUtility.InvokePostHttpClient<OverSightResponse, UpdateOverSightDocumentsRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }


        }



    }
}