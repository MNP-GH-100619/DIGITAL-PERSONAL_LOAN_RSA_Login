using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportDetailsController:Controller
    {
        ReportDetailsManager manager = new ReportDetailsManager();
        //[HttpGet]


        //public ActionResult<ReportDetailsResponse> Get()
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ReportDetailsResponse loanApplicantResponse = manager.getData();
        //        return Ok(loanApplicantResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("GenerateReport")]
        public ActionResult<GenerateReportResponse> GenerateRpt([FromBody]GenerateReportRequests request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse loanApplicantResponse = manager.GenerateReport(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("GetNewDataReport")]
        public ActionResult<GenerateNewReportResponse> GenerateNewDataRpt([FromBody]GetNewDataReportRequest request)
        {
            if (ModelState.IsValid)
            {
             GenerateNewReportResponse  NewReportDataResponce = manager.GeneratneweReport(request);
                return Ok(NewReportDataResponce);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GetAllReport")]
        public ActionResult<GenerateAllReportResponse> GenerateRpt([FromBody]GetNewDataReportRequest request)
        {
            if (ModelState.IsValid)
            {
                GenerateAllReportResponse NewReportDataResponce = manager.GeneratReport(request);
                return Ok(NewReportDataResponce);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }





        [HttpPost("DrillDownReports")]


        public ActionResult<GenerateReportResponse> GenerateDrilldown([FromBody]DrilldownReportsRequest request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse loanApplicantResponse = manager.getDrilldows(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }






        [HttpPost("ReportDetailsByID")]


        public ActionResult<GenerateReportResponse> GetbyID([FromBody]DataByIdrequest request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse loanApplicantResponse = manager.getDataById(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("GenerateLevel3Report")]
        public ActionResult<GenerateReportResponse> GetRptLevel3([FromBody]DataByIdrequest request)
        {
            if (ModelState.IsValid)
            {
                GenerateReportResponse loanApplicantResponse = manager.getReportLvl3(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



     

        [HttpPost("ComboFill")]


        public ActionResult<ComboFillResponse> Combofill([FromBody]ComboFillRequest request)
        {
            if (ModelState.IsValid)
            {
                ComboFillResponse loanApplicantResponse = manager.combofill(request);
                return Ok(loanApplicantResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("getReportDetails")]
        public ActionResult<ReportsDetailsResponse> GetReportDtl(getReportDetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                ReportDetailsManager reportManager = new ReportDetailsManager();
                return Ok(reportManager.GetReportDetails(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
