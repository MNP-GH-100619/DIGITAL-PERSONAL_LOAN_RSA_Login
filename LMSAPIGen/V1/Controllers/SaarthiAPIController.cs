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
    [Route("api/v1/SaarthiAPI")]
    [ApiController]
    public class SaarthiAPIController: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("Login")]
        public ActionResult<SaarthiApiResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.saarthiapiurl + "accounts/v1/o-login";
                //SaarthiApiResponse response = generalUtility.InvokePostHttpClient<SaarthiApiResponse, SaarthiApiRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("RefreshToken")]
        public ActionResult<RefreshTokenResponse> RefreshToken([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.saarthiapiurl + "accounts/v1/refresh_token";
                // RefreshTokenResponse response = generalUtility.InvokePostHttpClient<RefreshTokenResponse, RefreshTokenRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetStatus")]
        public ActionResult<GetStatusResponse> GetStatus([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.saarthiapiurl + "push/v1/status/push_to_system";
                // GetStatusResponse response = generalUtility.InvokePostHttpClient<GetStatusResponse, GetStatusRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("pushtosystem")]
        public ActionResult<PushtoSystemResponse> pushtosystem([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.saarthiapiurl+ "push/v1/push_to_system";
                // PushtoSystemResponse response = generalUtility.InvokePostHttpClientSaarthiAPI<PushtoSystemResponse, PushtoSystemRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("pushpaymentdetails")]
        public ActionResult<PushtoSystemResponse> pushpaymentdetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.saarthiapiurl + "push/v1/push_payment_details";
                // PushtoSystemResponse response = generalUtility.InvokePostHttpClientSaarthiAPI<PushtoSystemResponse, PushPaymentDetailsRequest>(request, Uri);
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
