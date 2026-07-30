using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/VerifyCustomerOTP")]
    public class VerifyCustomerOTPController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("VerifyCustomer_Login_OTP")]
        public ActionResult<VerifyAgreementOTPResponse> CustomerLoginOTP([FromBody] VerifyCustomerOTPRequest request)
        {
            if (ModelState.IsValid)
            {
                string otp = generalUtility.DecryptPassword(request.OTP);
                string cust_id = generalUtility.DecryptPassword(request.customerId);

                VerifyCustomerOTPRequest mreq=new VerifyCustomerOTPRequest();
                mreq.OTP = otp;
                mreq.customerId = cust_id;

                string Uri = appConfiguration.BaseUrlGen + "v1/VerifyCustomerOTP/Verify_CustomerLogin_OTP";
                VerifyAgreementOTPResponse response = generalUtility.InvokePostHttpClient<VerifyAgreementOTPResponse, VerifyCustomerOTPRequest>(mreq, Uri);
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
