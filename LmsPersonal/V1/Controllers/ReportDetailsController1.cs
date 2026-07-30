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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportDetailsController1 : Controller
    {
        ReportDetailsManager1 manager = new ReportDetailsManager1();

        [HttpGet("ComboFill1")]


        public ActionResult<ComboFillResponse1> Combofill([FromQuery]ComboFillRequest1 request)
        {
            if (ModelState.IsValid)
            {
                ComboFillResponse1 loanApplicantResponse = manager.combofill1(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GenerateReport1")]
        public ActionResult<GenerateReportResponse1> GenerateRpt([FromQuery]GenerateReportRequests1 request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse1 loanApplicantResponse = manager.GenerateReport1(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("DrillDownReports1")]


        public ActionResult<GenerateReportResponse1> GenerateDrilldown1([FromQuery]DrilldownReportsRequest1 request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse1 loanApplicantResponse = manager.getDrilldows1(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
