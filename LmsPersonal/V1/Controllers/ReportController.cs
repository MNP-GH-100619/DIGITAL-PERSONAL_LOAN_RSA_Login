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

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Reports")]
    public class ReportController : Controller
    {
        [HttpPost("getAccountStatement")]
        public ActionResult<LoginResponse> Get([FromBody]AccountStatementRequest accountStatementRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetAccountStatement(accountStatementRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getEligibleCustList")]
        public ActionResult<EligibleCustomerListResponse> Get()
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetEligibleCustomerList());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerList")]
        public ActionResult<CustomerListResponse> Get([FromBody]CustomerListRequest customerListRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCustomerList(customerListRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getDisbursementData")]
        public ActionResult<DisbursementDataResponse> Get([FromBody]DisbursementDataRequest disbursementDataRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDisbursementData(disbursementDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getDisbursementDetails")]
        public ActionResult<DisbursementDetailsResponse> Get([FromBody]DisbursementDetailsRequest disbursementDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDisbursementDetails(disbursementDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCollectionDetails")]
        public ActionResult<CollectionDataResponse> Get1([FromBody]DisbursementDetailsRequest disbursementDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCollectionData(disbursementDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCollectionDataDetails")]
        public ActionResult<CollectionDtlDataResponse> Get2([FromBody]DisbursementDataRequest disbursementDataRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCollectionDtlData(disbursementDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getOutstandingData")]
        public ActionResult<OutstandingDataResponse> Get(defaultparam request)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetOutstandingDetails(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpGet("getOutstandingData")]
        //public ActionResult<OutstandingDataResponse> Get1(defaultparam flag)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ReportManager reportManager = new ReportManager();
        //        return Ok(reportManager.GetOutstandingDetails(flag));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("getCustomerDetails")]
        public ActionResult<CustomerDetailsPlResponse> Get2([FromBody]CustomerDetailsPlRequest customerDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCustomerDetails(customerDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getDueList")]
        public ActionResult<DueListResponse> GetDueList([FromBody]DueListrequest duelistRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDueList(duelistRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerWiseOutstanding")]
        public ActionResult<CustomerOutstandingDataResponse> GetCustomerWiseOutstanding([FromBody]CustomerOutstandingListrequest custoutstandlistRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetCustomerWiseOutstanding(custoutstandlistRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getDisbursementReport")]
        public ActionResult<DisbursementReportDataResponse> GetDisbursementReport([FromBody]DisbursementReportrequest disblistRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetDisbursementReport(disblistRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getWeeklyReturnRBIReport")]
        public ActionResult<WeeklyReturnReportDataResponse> GetWeeklyReturnRBIReport([FromBody]WeeklyReturnReportrequest weeklylistRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.GetWeeklyReturnRBIReport(weeklylistRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getArbitrationReport")]
        public ActionResult<ArbitrationReportDataResponse> GetArbitrationReport([FromBody]ArbitrationReportrequest arbrptRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.getArbitrationReport(arbrptRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerDetailsByCustomerid")]
        public ActionResult<CustomerDetailsGetResponse> getCustomerDetailsByCustomerid([FromBody]CustomerDetailsGetRequest customerDetailsRequest)
        {
            if (ModelState.IsValid)
            {
                ReportManager reportManager = new ReportManager();
                return Ok(reportManager.getCustomerDetailsByCustomerid(customerDetailsRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
