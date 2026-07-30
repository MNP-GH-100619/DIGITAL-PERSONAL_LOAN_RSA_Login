using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/SmsAndMail")]
    public class SmsAndMailController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("Customer_Login_OTP")]
        public ActionResult<CustomerOTP_Response> CustomerLoginOTP([FromBody] CustomerOTP_Request request)
        {
            if (ModelState.IsValid)
            {
                string cust_id = generalUtility.DecryptPassword(request.Cust_Id);
                CustomerOTP_Request mreq= new CustomerOTP_Request();
                mreq.Cust_Id = cust_id;
                string Uri = "http://uatsrv.manappuram.net/plapi_new_private/api/v1/SmsAndMail/Customer_Login_OTP";
                //string Uri = "http://twsrv.manappuram.net/plapi_private_new/api/v1/SmsAndMail/Customer_Login_OTP";
                CustomerOTP_Response response = generalUtility.InvokePostHttpClient<CustomerOTP_Response, CustomerOTP_Request>(mreq, Uri);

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
