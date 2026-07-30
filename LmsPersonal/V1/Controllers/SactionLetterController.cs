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
    [Route("api/v1/SactionLetter")]
    public class SactionLetterController : Controller
    {
        SactionLetterManager manager = new SactionLetterManager();
        [HttpGet("GetSactionLetterDetails")]
        public ActionResult<SactionLetterResponse> GetSactionLetterDetails([FromQuery]SactionLetterRequest request)
        {
            if (ModelState.IsValid)
            {

                return Ok(manager.GetSactionLetterDetails(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
