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
    public class ReportDetailsController1 : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();


        [HttpGet("ComboFill1")]

        public ActionResult<ComboFillResponse1> Combofill1([FromQuery]ComboFillRequest1 request)
        {
            if (ModelState.IsValid)
            {
                string combo_id1 = generalUtility.DecryptPassword(request. combo_id);
                string firmId1 = generalUtility.DecryptPassword(request. firmId);
                string flag1 = generalUtility.DecryptPassword(request. flag);
                string id1 = generalUtility.DecryptPassword(request. id);
                string productId1 = generalUtility.DecryptPassword(request. productId);
                string report_id1 = generalUtility.DecryptPassword(request. report_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails1/ComboFill1?combo_id=" + Convert.ToInt32(combo_id1) + "&report_id=" + Convert.ToInt32(report_id1) + "&flag=" + Convert.ToInt32(flag1) + "&id=" + id1 + "&productId=" + Convert.ToInt32(productId1) + "&firmId=" + Convert.ToInt32(firmId1) + "";
                //ComboFillResponse1 response = generalUtility.InvokeGetHttpClientWithoutRequest<ComboFillResponse1>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GenerateReport1")]
        public ActionResult<GenerateReportResponse1> GenerateRpt1([FromQuery]GenerateReportRequests1 request)
        {
            if (ModelState.IsValid)
            {
                string firmId1 = generalUtility.DecryptPassword(request. firmId);
                string param11 = generalUtility.DecryptPassword(request. param1);
                string param21 = generalUtility.DecryptPassword(request. param2);
                string param31 = generalUtility.DecryptPassword(request. param3);
                string param41 = generalUtility.DecryptPassword(request. param4);
                string param51 = generalUtility.DecryptPassword(request. param5);
                string param61 = generalUtility.DecryptPassword(request. param6);
                string param71 = generalUtility.DecryptPassword(request. param7);
                string productId1 = generalUtility.DecryptPassword(request. productId);
                string reportId1 = generalUtility.DecryptPassword(request. reportId);
                string type1 = generalUtility.DecryptPassword(request. type);
                string userId1 = generalUtility.DecryptPassword(request. userId);
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails1/GenerateReport1?reportId=" + Convert.ToInt32(reportId1) + "&type=" + type1 + "&param1=" +param11 + "&param2=" + param21 + "&param3=" + param31 + "&param4=" + param41 + "&param5=" + param51 + "&param6=" + param61 + "&param7=" + param71 + "&productId=" + Convert.ToInt32(productId1) + "&firmId=" + Convert.ToInt32(firmId1) + "&userId=" + userId1 + "";
                //  GenerateReportResponse1 response = generalUtility.InvokeGetHttpClientWithoutRequest<GenerateReportResponse1>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string firmId1 = generalUtility.DecryptPassword(request. firmId);
                string level_no1 = generalUtility.DecryptPassword(request. level_no);
                string link_field1 = generalUtility.DecryptPassword(request. link_field);
                string link_value1 = generalUtility.DecryptPassword(request. link_value);
                string parms1 = generalUtility.DecryptPassword(request. parms);
                string productId1 = generalUtility.DecryptPassword(request.  productId);
                string report_id1 = generalUtility.DecryptPassword(request. report_id);
                string type1 = generalUtility.DecryptPassword(request. type);
              
                string Uri = appConfiguration.BaseUrlGen + "v1/ReportDetails1/DrillDownReports1?type=" +type1 + "&report_id=" + report_id1 + "&level_no=" + level_no1 + "&parms=" + parms1 + "&link_field=" + link_field1 + "&link_value=" + link_value1 + "&productId=" + Convert.ToInt32(productId1) + "&firmId=" + Convert.ToInt32(firmId1) + "";
                // GenerateReportResponse1 response = generalUtility.InvokeGetHttpClientWithoutRequest<GenerateReportResponse1>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
