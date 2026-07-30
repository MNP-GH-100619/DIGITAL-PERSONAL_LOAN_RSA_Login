using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LmsPersonal.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SMSController : ControllerBase
    {
        SMSDataManager smsDataManager = new SMSDataManager();
        [HttpPost("sendSMS")]
        public ActionResult<SMSDataResponse> Post([FromBody]SMSDataRequest smsDataRequest)
        {
            if (ModelState.IsValid)
            {
                return Ok(smsDataManager.sendSMS(smsDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SendOTP")]
        public ActionResult<SendOTPResponse> PostSendOTP(string customerID)
        {          
            if (ModelState.IsValid)
            {
                SendOTPResponse sendOTPResponse = smsDataManager.sendOtp(customerID);
                return Ok(sendOTPResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}