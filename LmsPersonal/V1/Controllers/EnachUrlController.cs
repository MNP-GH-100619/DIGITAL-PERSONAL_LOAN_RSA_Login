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
    [Route("api/v1/EnachUrl")]
    public class EnachUrlController : Controller
    {

        EnachUrlManager Manager = new EnachUrlManager();
        [HttpPost("EnachUrl")]
        public ActionResult<EnachUrlResponse> Get([FromBody]EnachUrlRequest request)
        {
            if (ModelState.IsValid)
            {

                return Ok(Manager.EnachUrl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
