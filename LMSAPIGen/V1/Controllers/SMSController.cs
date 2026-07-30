using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class SMSController : ControllerBase
    {
        
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        //SMSDataManager smsDataManager = new SMSDataManager();
        [HttpPost("sendSMS")]
        public ActionResult<SMSDataResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SMS/sendSMS";
                // SMSDataResponse response = generalUtility.InvokePostHttpClient<SMSDataResponse, SMSDataRequest>(smsDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("sendOTP")]
        public ActionResult<SendOTPResponse> Post(string customerID)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/SMS/SendOTP";
                SendOTPResponse response = generalUtility.InvokePostHttpClient<SendOTPResponse, string>(customerID, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}