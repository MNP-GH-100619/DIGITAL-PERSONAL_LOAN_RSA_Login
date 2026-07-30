using GlobalLibrary;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace LMSAPIGen.V1.Controllers
{
   //[TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ReportController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("getAccountStatement")]
        public ActionResult<AccountStatementResponse> Get([FromBody] AccountStatementRequest Request)
        {
            if (ModelState.IsValid)
            {

                string firm = generalUtility.DecryptPassword(Request.FIRM_ID);
                string loan = generalUtility.DecryptPassword(Request.LOAN_NO);
                string acc = generalUtility.DecryptPassword(Request.ACCOUNT_NO);
                string fdt = generalUtility.DecryptPassword(Request.FROM_DT);
                string tdt=generalUtility.DecryptPassword(Request.TO_DT);
                AccountStatementRequest1 mreq=new AccountStatementRequest1();
                mreq.FIRM_ID=int.Parse(firm);
                mreq.LOAN_NO=loan;
                mreq.ACCOUNT_NO =int.Parse( acc);
                mreq.FROM_DT=fdt;
                mreq.TO_DT=tdt;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getAccountStatement";
                AccountStatementResponse response = generalUtility.InvokePostHttpClient<AccountStatementResponse, AccountStatementRequest1>(mreq, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("getEligibleCustList")]
        public ActionResult<EligibleCustomerListResponse> Get(string flag=null)
        {
            if (ModelState.IsValid)
            {

                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getEligibleCustList";
                 EligibleCustomerListResponse response = generalUtility.InvokePostHttpClient<EligibleCustomerListResponse,string>(flag, Uri);
               // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getCustomerList")]
        public ActionResult<CustomerListResponse> Get1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerList";
                // CustomerListResponse response = generalUtility.InvokePostHttpClient<CustomerListResponse, CustomerListRequest>(customerListRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getDisbursementData")]
        public ActionResult<DisbursementDataResponse> Get2([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDisbursementData";
                // DisbursementDataResponse response = generalUtility.InvokePostHttpClient<DisbursementDataResponse, DisbursementDataRequest>(disbursementDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getDisbursementDetails")]
        public ActionResult<DisbursementDetailsResponse> Get3([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDisbursementDetails";
                // DisbursementDetailsResponse response = generalUtility.InvokePostHttpClient<DisbursementDetailsResponse, DisbursementDetailsRequest>(disbursementDetailsRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCollectionDetails")]
        public ActionResult<CollectionDataResponse> Get12([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCollectionDetails";
                //CollectionDataResponse response = generalUtility.InvokePostHttpClient<CollectionDataResponse, DisbursementDetailsRequest>(disbursementDetailsRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getCollectionDataDetails")]
        public ActionResult<CollectionDtlDataResponse> Get21([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCollectionDataDetails";
                // CollectionDtlDataResponse response = generalUtility.InvokePostHttpClient<CollectionDtlDataResponse, DisbursementDataRequest>(disbursementDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getOutstandingData")]
        public ActionResult<OutstandingDataResponse> Get(defaultparam flag)
        {
            if (ModelState.IsValid)
            {
                 
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getOutstandingData";
                OutstandingDataResponse response = generalUtility.InvokePostHttpClient<OutstandingDataResponse, defaultparam>(flag, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getCustomerDetails")]
        public ActionResult<CustomerDetailsPlResponse> Get11([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerDetails";
                //CustomerDetailsPlResponse response = generalUtility.InvokePostHttpClient<CustomerDetailsPlResponse, CustomerDetailsPlRequest>(customerDetailsRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getDueList")]
        public ActionResult<DueListResponse> GetDueList([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDueList";
                //DueListResponse response = generalUtility.InvokePostHttpClient<DueListResponse, DueListrequest>(duelistRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerWiseOutstanding")]
        public ActionResult<CustomerOutstandingDataResponse> GetCustomerWiseOutstanding([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerWiseOutstanding";
                //CustomerOutstandingDataResponse response = generalUtility.InvokePostHttpClient<CustomerOutstandingDataResponse, CustomerOutstandingListrequest>(custoutstandlistRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getDisbursementReport")]
        public ActionResult<DisbursementReportDataResponse> GetDisbursementReport([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getDisbursementReport";
                //DisbursementReportDataResponse response = generalUtility.InvokePostHttpClient<DisbursementReportDataResponse, DisbursementReportrequest>(disblistRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getWeeklyReturnRBIReport")]
        public ActionResult<WeeklyReturnReportDataResponse> GetWeeklyReturnRBIReport([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getWeeklyReturnRBIReport";
                //WeeklyReturnReportDataResponse response = generalUtility.InvokePostHttpClient<WeeklyReturnReportDataResponse, WeeklyReturnReportrequest>(weeklylistRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getArbitrationReport")]
        public ActionResult<ArbitrationReportDataResponse> GetArbitrationReport([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getArbitrationReport";
                // ArbitrationReportDataResponse response = generalUtility.InvokePostHttpClient<ArbitrationReportDataResponse, ArbitrationReportrequest>(arbrptRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerDetailsByCustomerid")]
        public ActionResult<CustomerDetailsGetResponse> getCustomerDetailsByCustomerid([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Reports/getCustomerDetailsByCustomerid";
                //CustomerDetailsGetResponse response = generalUtility.InvokePostHttpClient<CustomerDetailsGetResponse, CustomerDetailsGetRequest>(customerDetailsRequest, Uri);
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
