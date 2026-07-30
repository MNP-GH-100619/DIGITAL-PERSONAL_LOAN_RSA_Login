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
    [Route("api/v1/LoanAccountStatus")]
    [ApiController]
    public class LoanAccountStatusController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        public ActionResult<LoanAccountStatusResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanAccountStatus";
                // LoanAccountStatusResponse response = generalUtility.InvokePostHttpClient<LoanAccountStatusResponse, LoanAccountStatusRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("APPROVAL")]
        public ActionResult<ApprovalResponse> Approve([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanAccountStatus/APPROVAL";
                //  ApprovalResponse response = generalUtility.InvokePostHttpClient<ApprovalResponse,ApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetRequestData")]
        public ActionResult<GetRequestDataResponse> GetData([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanAccountStatus/GetRequestData";
                // GetRequestDataResponse response = generalUtility.InvokePostHttpClient<GetRequestDataResponse, GetRequestDataRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDashBoardData")]
        public ActionResult<GetDashBoardDataResponse> GetDatas(EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoanAccountStatus/GetDasboardData";
                //GetDashBoardDataResponse response = generalUtility.InvokePostHttpClient<GetDashBoardDataResponse, GetDashBoardRequest>(Request,Uri);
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
