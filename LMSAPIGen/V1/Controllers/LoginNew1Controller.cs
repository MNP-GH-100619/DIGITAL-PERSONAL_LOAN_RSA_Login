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
   // [TokenValidator]
    [Route("api/v1/LoginNew1")]
    [ApiController]
    public class LoginNew1Controller : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        public ActionResult<LoginResponse1> Post([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/LoginNew1";
                string token = HttpContext.Request.Headers["Authorization"];
                // LoginResponse1 response = generalUtility.InvokePostHttpClient<LoginResponse1, LoginRequest1>(userLogin, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp2(str, Uri, token);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("DeleteLogin")]
        public ActionResult<LogoutResponse1> Delete([FromBody]LogoutRequest1 logoutRequest)
        {
            LogoutResponse1 logoutResponse = new LogoutResponse1();
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/LoginNew1/DeleteLogin";
                LogoutResponse1 response = generalUtility.InvokePostHttpClient<LogoutResponse1, LogoutRequest1>(logoutRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
