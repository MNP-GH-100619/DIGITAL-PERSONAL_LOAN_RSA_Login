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
    [Route("api/v1/StagewiseLog")]
    public class StagewiseLogController : Controller
    {
        StagewiseLogManager manager = new StagewiseLogManager();
        [HttpPost]
        public ActionResult<StagewiseLogResponse> Post([FromBody]StagewiseLogRequest request)
        {
            if (ModelState.IsValid)
            {
                StagewiseLogResponse stagewiseLogResponse = manager.SaveLog(request);
                return Ok(stagewiseLogResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

       
    }
}
