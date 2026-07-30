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
    [Route("api/v1/AgreementSearch")]
    public class AgreementSearchController : Controller
    {
        AgreementSearchManager manager = new AgreementSearchManager();
        [HttpPost("AgreementSearch")]
        public ActionResult<AgreementSearchResponse> AgreementSearch([FromBody] AgreementSearchRequest request)
        {

            if (ModelState.IsValid)
            {
                AgreementSearchResponse Response = manager.AgreementSearch(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
