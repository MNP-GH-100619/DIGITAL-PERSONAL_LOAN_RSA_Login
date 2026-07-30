using GlobalLibrary;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
//using LMSAPIGen.V1.Models.Response;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
   // [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    //[TokenValidator]
    public class InstCollectionController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection";
                // InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, InstCollectionRequest>(instCollectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanDetails")]
        public ActionResult<LoanDetailsResponse> Get([FromBody] LoanGetDataRequest Request)
        {
            if (ModelState.IsValid)
            {
               
               
                string loanid = generalUtility.DecryptPassword(Request.LOAN_ID);

                string typeid = generalUtility.DecryptPassword(Request.TYPE_ID);


               
                LoanGetDataRequest marequest = new LoanGetDataRequest();

                marequest.LOAN_ID = loanid;
                marequest.TYPE_ID = typeid;

                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getLoanDetails";
                 LoanDetailsResponse response = generalUtility.InvokePostHttpClient<LoanDetailsResponse, LoanGetDataRequest>(marequest, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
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
        [HttpPost("getCustomerPhone")]
        public ActionResult<CustomerListResponse> Gett([FromBody] getCustDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {

                string cust_id = generalUtility.DecryptPassword(Request.custID);
                getCustDetailsRequest request = new getCustDetailsRequest();
                request.custID = cust_id;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getCustomerPhone";
                CustomerListResponse response = generalUtility.InvokePostHttpClient<CustomerListResponse, getCustDetailsRequest>(request, Uri);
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

        [HttpPost("getLoanData")]
        public ActionResult<LoanSearchResponse> Gettt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getLoanData";
                // LoanSearchResponse response = generalUtility.InvokePostHttpClient<LoanSearchResponse, LoanSearchRequest>(loanSearchRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getSearchData")]
        public ActionResult<CommonMasterReponse> Get1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getSearchData";
                // CommonMasterReponse response = generalUtility.InvokePostHttpClient<CommonMasterReponse, defaultparam>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPaymentModes")]
        public ActionResult<PaymentModeResponse> Get2([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getPaymentModes";
                // PaymentModeResponse response = generalUtility.InvokePostHttpClient<PaymentModeResponse, getPaymentModesRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getSubAccountDetails")]
        public ActionResult<SubAccountSearchResponse> Get3([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getSubAccountDetails";
                //SubAccountSearchResponse response = generalUtility.InvokePostHttpClient<SubAccountSearchResponse, SubAccountSearchRequest>(subAccountSearchRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InstCollectionBranch")]
        public ActionResult<InstCollectionResponse> AddInstCollectionBranch([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/InstCollectionBranch";
                // InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, InstCollectionRequest>(instCollectionRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getallLoanDetails")]
        public ActionResult<LoanSearchResponse> getallLoanDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentCollection/getallLoanDetails";
                // LoanSearchResponse response = generalUtility.InvokePostHttpClient<LoanSearchResponse, LoanSearchRequest>(loanSearchRequest, Uri);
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
