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
    [Route("api/v1/ReportBulkDtls")]
    public class ReportBulkDtlsController : Controller
    {
        [HttpPost("GetBulkReportDtls")]
        public ActionResult<ReportBulkDtlsResponse> GetBulkReportDtls([FromBody]ReportBulkDtlsRequest Request)
        {
            if (ModelState.IsValid)
            {
                ReportBulkDtlsManager manager = new ReportBulkDtlsManager();
                return Ok(manager.GetBulkReportDtls(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
