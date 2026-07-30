
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportDetailsController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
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
        public ActionResult<GenerateReportResponse> GenerateRpt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/GenerateReport";
                // GenerateReportResponse response = generalUtility.InvokePostHttpClient<GenerateReportResponse, GenerateReportRequests>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetNewDataReport")]
        public ActionResult<GenerateNewReportResponse> GenerateNewDataRpt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/GetNewDataReport";
                // GenerateNewReportResponse response = generalUtility.InvokePostHttpClient<GenerateNewReportResponse, GetNewDataReportRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetAllReport")]
        public ActionResult<GenerateAllReportResponse> GenerateRpt1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/GetNewDataReport";
                // GenerateAllReportResponse response = generalUtility.InvokePostHttpClient<GenerateAllReportResponse, GetNewDataReportRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("DrillDownReports")]
        public ActionResult<GenerateReportResponse> GenerateDrilldown([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/DrillDownReports";
                // GenerateReportResponse response = generalUtility.InvokePostHttpClient<GenerateReportResponse, DrilldownReportsRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }






        //[HttpGet("ReportDetailsByID")]


        //public ActionResult<GenerateReportResponse> GetbyID([FromQuery]DataByIdrequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/ReportDetailsByID?type="+request.type+"&report_id="+request.report_id+"&parms="+request.parms+"";
        //        GenerateReportResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GenerateReportResponse>(Uri, null);
        //        return Ok(response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}



       



     

        [HttpPost("ComboFill")]

        public ActionResult<ComboFillResponse> Combofill([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/ComboFill";
                //ComboFillResponse response = generalUtility.InvokePostHttpClient<ComboFillResponse, ComboFillRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getReportDetails")]
        public ActionResult<ReportsDetailsResponse> GetReportDtl(EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails/getReportDetails";
                // ReportsDetailsResponse response = generalUtility.InvokePostHttpClient<ReportsDetailsResponse, getReportDetailsRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
