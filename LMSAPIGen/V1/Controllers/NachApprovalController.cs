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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NachApprovalController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("GetNachApproval")]
        public ActionResult<NachApprovalResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NachApproval/GetNachApproval";
                // NachApprovalResponse response = generalUtility.InvokePostHttpClient<NachApprovalResponse, NachApprovalRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("NachApprovalUpdate")]
        public ActionResult<NachApprovalUpdateResponse> NachApprovalUpdate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NachApproval/NachApprovalUpdate";
                // NachApprovalUpdateResponse response = generalUtility.InvokePostHttpClient<NachApprovalUpdateResponse, NachApprovalUpdateRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("NachApprovalLoad")]
        public ActionResult<NachApprovalLoadResponse> NachApprovalLoad([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/NachApproval/NachApprovalLoad";
                // NachApprovalLoadResponse response = generalUtility.InvokePostHttpClient<NachApprovalLoadResponse, NachApprovalLoad>(Request, Uri);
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

