using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/OTP")]
    public class OTPController : Controller
    {
        OTPManager manager = new OTPManager();
        [HttpPost]
        public ActionResult<OTPResponse> GetOTP([FromBody]OTPRequest request)
        {
            if (ModelState.IsValid)
            {
                OTPResponse response = manager.GetOTP(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      
        [HttpPost("VerifyOTP")]
        public ActionResult<VerifyOTPResponse> VerifyOTP([FromBody]VerifyOTPRequest request)
        {
            if (ModelState.IsValid)
            {
                VerifyOTPResponse response = manager.VerifyOTP(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EligibilityChecking")]
        public ActionResult<EligiblityCheckingResponse> EligibilityChecking([FromBody]EligibilityCheckingRequest request)
        {
            if (ModelState.IsValid)
            {
                EligiblityCheckingResponse response = manager.EligibilityChecking(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("agreementOTP")]
        public ActionResult<OTPResponse> AgreementOTP([FromBody]OTPRequest request)
        {
            if (ModelState.IsValid)
            {
                OTPResponse response = manager.GetAgreementOTP(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("VerifyAgreementOTP")]
        public ActionResult<VerifyAgreementOTPResponse> VerifyAgreementOTP([FromBody]VerifyOTPRequest request)
        {
            if (ModelState.IsValid)
            {
                VerifyOTPResponse response = manager.VerifyAgreementOTP(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}