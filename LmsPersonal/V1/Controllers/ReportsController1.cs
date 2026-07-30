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
    [Route("api/v1/Reports1")]
    public class ReportsController1 : Controller
    {
        ReportsManager1 objManager = new ReportsManager1();

        [HttpGet("GetReportsUser1")]
        public ActionResult<GetReportResponse1> GetReportsUser1([FromQuery]GetReportRequest1 Request)
        {
            if (ModelState.IsValid)
            {
                GetReportResponse1 Response = objManager.GetReportsUser1(Request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
