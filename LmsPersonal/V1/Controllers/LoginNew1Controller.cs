using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/LoginNew1")]
    public class LoginNew1Controller : Controller
    {
        [HttpGet("GetLoginDetails")]
        public ActionResult<NewLoginResponse> GetLoginDetails([FromQuery]NewLoginRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoginNew1Manager loginNew1 = new LoginNew1Manager();
                return Ok(loginNew1.GetLoginDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoginResponse1> Post([FromBody] LoginRequest1 userLogin)
        {
            if (ModelState.IsValid)
            {
                LoginNew1Manager login = new LoginNew1Manager();
                return Ok(login.userLogin(userLogin));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        // DELETE api/login/5
        [HttpPost("DeleteLogin")]
        public ActionResult<LogoutResponse1> Delete([FromBody]LogoutRequest1 logoutRequest)
        {
            LogoutResponse1 logoutResponse = new LogoutResponse1();
            if (ModelState.IsValid)
            {
                LoginNew1Manager login = new LoginNew1Manager();
                return Ok(login.userLogout(logoutRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("ValidateToken")]
        public ActionResult<ValidationResponse> ValidateToken([FromBody]ValidationRequest validationRequest)
        {
            ValidationResponse validationResponse = new ValidationResponse();
            if (ModelState.IsValid)
            {
                LoginNew1Manager login = new LoginNew1Manager();
                return Ok(login.ValidateToken(validationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
