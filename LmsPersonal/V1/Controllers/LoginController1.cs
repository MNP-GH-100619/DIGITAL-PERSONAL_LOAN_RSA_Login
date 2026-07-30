using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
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
    [Route("api/v1/Login1")]
    public class LoginController1 : Controller
    {
        [HttpGet("GetUseridLoginDetails1")]
        public ActionResult<LoginuserdetailsResponse1> GetUseridLoginDetails1([FromQuery]LoginUserDetailsRequest1 loanuserRequest)
        {
            if (ModelState.IsValid)
            {
                LoginBLL1 login = new LoginBLL1();
                return Ok(login.GetUseridLoginDetails1(loanuserRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<NewMafilLoginResponse> Post([FromBody] NewMafilLoginRequest userLogin)
        {
            if (ModelState.IsValid)
            {
                LoginBLL2 login = new LoginBLL2();
                return Ok(login.userLogin(userLogin));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
