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
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
   //[TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class DisbursementController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("getDate")]
        public ActionResult<GetDateResponse> Get1(defaultparam Request)
        {
            if (ModelState.IsValid)
            {
                int flags = int.Parse(generalUtility.DecryptPassword(Request.flag.ToString()));


                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getDate";

                defaultparam mafilrequestt = new defaultparam();
                mafilrequestt.flag = flags;
                GetDateResponse response = generalUtility.InvokePostHttpClient<GetDateResponse, defaultparam>(mafilrequestt, Uri);

                //GetDateResponse response = generalUtility.InvokePostHttpClient<GetDateResponse, defaultparam>(request, Uri);
                // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
                //return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerDetails")]
        public ActionResult<CustomerDetailsResponse> Get([FromBody] CustomerDetailsGetRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loginid = generalUtility.DecryptPassword(Request.LoginID);
                string token=Request.token;

              
               
                CustomerDetailsGetRequest mafilrequestt = new CustomerDetailsGetRequest();
                
                mafilrequestt.LoginID = loginid;
                mafilrequestt.token= token;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getCustomerDetails";
              
                CustomerDetailsResponse response = generalUtility.InvokePostHttpClient<CustomerDetailsResponse, CustomerDetailsGetRequest>(mafilrequestt, Uri);

                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);


                //return Ok(response);//EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }






        [HttpPost("getCustomerDetailsByLoanID")]
        public ActionResult<CustomerDetailsResponse> GetNewDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getCustomerDetailsByLoanID";
                // CustomerDetailsResponse response = generalUtility.InvokePostHttpClient<CustomerDetailsResponse, CustomerGetRequest>(customerGetRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getTypes")]
        public ActionResult<CollectionTypeResponse> Gett(EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getTypes";
                // CollectionTypeResponse response = generalUtility.InvokePostHttpClient<CollectionTypeResponse, TypeRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCollectionType")]
        public ActionResult<CollectionTypeResponse> Geett([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getCollectionType";
                // CollectionTypeResponse response = generalUtility.InvokePostHttpClient<CollectionTypeResponse,getCollectionTypeRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanDetails")]
        public ActionResult<LoanDetailsResponse> Gettt([FromBody] LoanGetDataRequest Request)
        {
            if (ModelState.IsValid)
            {

                string loanid = generalUtility.DecryptPassword(Request.LOAN_ID);

                string typeid=generalUtility.DecryptPassword(Request.TYPE_ID);


                //string str = Request.inputdata;
                //string str = Request.inputdata;
                LoanGetDataRequest marequest = new LoanGetDataRequest();

                marequest.LOAN_ID = loanid; 
                marequest.TYPE_ID = typeid;

                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getLoanDetails";
                LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest>(Request, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                //return Ok(response);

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
        [HttpPost("getApplicationDetails")]
        public ActionResult<ApplicationDetailsResponse> Gtet([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getApplicationDetails";
                // ApplicationDetailsResponse response = generalUtility.InvokePostHttpClient<ApplicationDetailsResponse, ApplicationDetailsGetRequest>(applicationDetailsGetRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getSchemeDetails")]
        public ActionResult<SchemeDetailsResponse> Gttet([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getSchemeDetails";
                //  SchemeDetailsResponse response = generalUtility.InvokePostHttpClient<SchemeDetailsResponse, SchemeGetDataRequest>(schemeGetDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getBankDetails")]
        public ActionResult<BankDetailsResponse> Getttt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/getBankDetails";
                // BankDetailsResponse response = generalUtility.InvokePostHttpClient<BankDetailsResponse, getCustDetailsRequest>(custID, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement";
                // InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, LoanConfirmationRequest>(loanConfirmationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("agreementDetails")]
        public ActionResult<AgreementResponse> GetAgreementDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/agreementDetails";
                // AgreementResponse response = generalUtility.InvokePostHttpClient<AgreementResponse, AgreementDataRequest>(agreementDataRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("LoanCancelRequest")]
        public ActionResult<LoanCancelDtlResponse> pPost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/LoanCancelRequest";
                // LoanCancelDtlResponse response = generalUtility.InvokePostHttpClient<LoanCancelDtlResponse, LoanCancelRequest>(objRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetLoanCancelDetails")]
        public ActionResult<LoanCancelDtlResponse> GetAgreementDetails()
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/GetLoanCancelDetails";
                //LoanCancelDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanCancelDtlResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanCancelApproval")]
        public ActionResult<LoanCancelApprovalResponse> Posst([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Disbursement/LoanCancelApproval";
                // LoanCancelApprovalResponse response = generalUtility.InvokePostHttpClient<LoanCancelApprovalResponse, LoanCancelApprovalRequest>(objRequest, Uri);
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
