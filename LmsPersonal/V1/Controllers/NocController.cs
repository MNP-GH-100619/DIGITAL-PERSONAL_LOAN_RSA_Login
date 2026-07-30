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
    [Route("api/v1/Noc")]
    public class NocController : Controller
    {
        [HttpGet("GetNocDetails")]
        public ActionResult<NocResponse> GetNocDetails([FromQuery]NocRequest Request)
        {
            if (ModelState.IsValid)
            {
                NocManager nocManager = new NocManager();
                return Ok(nocManager.GetNocDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
