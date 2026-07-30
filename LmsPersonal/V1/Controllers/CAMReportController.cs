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
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Response;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/CAMReport")]
    public class CAMReportController : Controller
    {
        [HttpPost("getCAMReport")]
        public ActionResult<CAMReportResponse> getCAMReport([FromBody]CAMReportRequest Request)
        {
            if (ModelState.IsValid)
            {
                CAMReportManager camBLL = new CAMReportManager();
                return Ok(camBLL.getCAMReport(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
      

    }
}
