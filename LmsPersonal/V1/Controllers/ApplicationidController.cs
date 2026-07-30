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
    [Route("api/v1/applicationid")]
    public class ApplicationidController : ControllerBase
    {
        [HttpGet("GetApplicationid")]
        public ActionResult<GetApplicationidResponse> Get([FromQuery]GetApplicationidRequest request)
        {
            if (ModelState.IsValid)
            {
                ApplicationidManager applicationidManager = new ApplicationidManager();
                return Ok(applicationidManager.Get(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("FetchTenure")]
        public ActionResult<FetchTenureNewResponce> FetchNewTenure([FromBody]FetchTenureNewRequest _FetchTenureNewRequest)
        {
            if(ModelState.IsValid)
            {
                ApplicationidManager applicationidManager = new ApplicationidManager();
                return Ok(applicationidManager.Gett(_FetchTenureNewRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
