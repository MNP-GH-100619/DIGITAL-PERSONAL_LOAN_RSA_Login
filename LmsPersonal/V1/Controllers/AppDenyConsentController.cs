using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AppDenyConsentController : ControllerBase
    {
        [HttpPost("allowdeny")]
        public ActionResult<DenyConstentResponse> Post([FromBody]DenyConstentRequest request)
        {
            if (ModelState.IsValid)
            {
                AppDenyConstentManager applicationidManager = new AppDenyConstentManager();
                return Ok(applicationidManager.add(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("Getdata")]
        public ActionResult<GetDenyConstentResponse> getdata([FromQuery]GetDenyConstentRequest req)
        {
            if (ModelState.IsValid)
            {
                AppDenyConstentManager applicationidManager = new AppDenyConstentManager();
                return Ok(applicationidManager.getdata(req));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

    }
}

