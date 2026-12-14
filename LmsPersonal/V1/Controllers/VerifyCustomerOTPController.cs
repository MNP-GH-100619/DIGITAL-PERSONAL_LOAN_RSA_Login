//using LmsPersonal.V1.BLL;
//using LmsPersonal.V1.Models.Request;
//using LmsPersonal.V1.Models.Response;
//using Microsoft.AspNetCore.Mvc;

//namespace LmsPersonal.V1.Controllers
//{
//    [Produces("application/json")]
//    [Route("api/v1/VerifyCustomerOTP")]
//    public class VerifyCustomerOTPController : Controller
//    {
//        [HttpPost("Verify_CustomerLogin_OTP")]
//        public ActionResult<VerifyAgreementOTPResponse> VerifyCustomerLoginOTP([FromBody] VerifyCustomerOTPRequest request)
//        {
//            if (ModelState.IsValid)
//            {
//                ExceptionMailManager bll = new ExceptionMailManager();
//                return Ok(bll.VerifyCustomerOTP(request));
//            }
//            else
//            {
//                return BadRequest(ModelState);
//            }
//        }
//    }
//}
