using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;

namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/OTP")]
    public class OTPController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        public ActionResult<OTPResponse> GetOTP([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OTP";
                // OTPResponse response = generalUtility.InvokePostHttpClient<OTPResponse, OTPRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("VerifyOTP")]
        public ActionResult<VerifyOTPResponse> VerifyOTP([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OTP/VerifyOTP";
                // VerifyOTPResponse response = generalUtility.InvokePostHttpClient<VerifyOTPResponse, VerifyOTPRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EligibilityChecking")]
        public ActionResult<EligiblityCheckingResponse> EligibilityChecking([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OTP/EligibilityChecking";
                //  EligiblityCheckingResponse response = generalUtility.InvokePostHttpClient<EligiblityCheckingResponse, EligibilityCheckingRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("agreementOTP")]
        public ActionResult<OTPResponse> AgreementOTP([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OTP/agreementOTP";
                //  OTPResponse response = generalUtility.InvokePostHttpClient<OTPResponse, OTPRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("VerifyAgreementOTP")]
        public ActionResult<VerifyAgreementOTPResponse> VerifyAgreementOTP([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/OTP/VerifyAgreementOTP";
                // VerifyOTPResponse response = generalUtility.InvokePostHttpClient<VerifyOTPResponse, VerifyOTPRequest>(request, Uri);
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