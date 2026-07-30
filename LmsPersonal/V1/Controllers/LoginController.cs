using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Login")]
    public class LoginController : Controller
    {
        [HttpPost("getEncryptedData")]
        public ActionResult<LoginResponse> Get([FromBody]LoginRequest loginRequest)
        {
            if (ModelState.IsValid)
            {
                LoginManager loginManager = new LoginManager();
                return Ok(loginManager.GetEncryptedData(loginRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<PayuLogResponse> Post([FromBody]PayuLogRequest payuLogRequest)
        {
            if (ModelState.IsValid)
            {
                LoginManager loginManager = new LoginManager();
                return Ok(loginManager.AddPayuLog(payuLogRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPut]
        //public ActionResult<PayuLogResponse> Put([FromBody]PayuLogUpdateRequest payuLogRequest)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        LoginManager loginManager = new LoginManager();
        //        return Ok(loginManager.UpdatePayuLog(payuLogRequest));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}
