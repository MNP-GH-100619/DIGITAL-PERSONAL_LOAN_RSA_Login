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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AppNewLoginController : Controller
    {

        [HttpPost ("NewAppLogin")]
        public ActionResult<AppNewLoginResponse> Post([FromBody]AppNewLoginRequest request)
        {
            if (ModelState.IsValid)
            {
                AppNewLoginManager Manager = new AppNewLoginManager();
                return Ok(Manager.Get(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
