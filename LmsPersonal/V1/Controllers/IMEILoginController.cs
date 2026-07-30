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
    [Route("api/v1/IMEILogin")]
    public class IMEILoginController : Controller
    {      
        [HttpPost]
        public ActionResult<PayuLogResponse> Post([FromBody]IMEILoginRequest iMEILoginRequest)
        {
            if (ModelState.IsValid)
            {
                IMEILoginManager loginManager = new IMEILoginManager();
                return Ok(loginManager.AddIMEILogin(iMEILoginRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }       
    }
}
