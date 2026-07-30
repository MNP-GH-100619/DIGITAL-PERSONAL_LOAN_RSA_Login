
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
   // [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/GetPayuDetails")]
    public class GetPayuDetailsController: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<GetPayuResponse> getDocId([FromBody] PayuTransIdRequest Request)
        {
            if (ModelState.IsValid)
            {
                string payu_transId = generalUtility.DecryptPassword(Request.payu_transId);
                PayuTransIdRequest request = new PayuTransIdRequest();
                request.payu_transId = payu_transId;
                string Uri = appConfiguration.BaseUrlGen + "v1/GetPayuDetails";
                GetPayuResponse response = generalUtility.InvokePostHttpClient<GetPayuResponse, PayuTransIdRequest>(request, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPayuDetailsByStatusID")]
        public ActionResult<GetPayuResponse> Get(EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/GetPayuDetails/getPayuDetailsByStatusID";
                // GetPayuResponse response = generalUtility.InvokePostHttpClient<GetPayuResponse, defaultparam>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPaymentModes")]
        public ActionResult<GetPaymentModeResponse> getpaymentmode(EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str =generalUtility.DecryptPassword( Request.inputdata);

                defaultparam dpm=new defaultparam();
                dpm.flag = '1';
                
                string Uri = appConfiguration.BaseUrlGen + "v1/GetPayuDetails/getPaymentModes";
                 GetPaymentModeResponse response = generalUtility.InvokePostHttpClient<GetPaymentModeResponse, defaultparam>(dpm, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
