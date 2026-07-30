using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;

namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BulkUploadController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("CustomerDetailsUpload")]
        public ActionResult<CustomerUploadResponse> CustomerDetailsUpload([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/BulkUpload/CustomerDetailsUpload";
                //CustomerUploadResponse response = generalUtility.InvokePostHttpClient<CustomerUploadResponse, CustomerUploadRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerLoanUploadDetailsForApproval")]
        public ActionResult<CustomerUploadResponse> getCustomerLoanUploadDetailsForApproval([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/BulkUpload/getCustomerLoanUploadDetailsForApproval";
                //  CustomerUploadResponse response = generalUtility.InvokePostHttpClient<CustomerUploadResponse, getCustomerLoanUploadApprovalRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerLoanUploadDetails")]
        public ActionResult<CustomerUploadResponse> getCustomerLoanUploadDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/BulkUpload/getCustomerLoanUploadDetails";
                // CustomerUploadResponse response = generalUtility.InvokePostHttpClient<CustomerUploadResponse, getCustomerLoanUploadRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddCustomerLoanUploadDetails")]
        public ActionResult<CustomerUploadResponse> AddCustomerLoanUploadDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/BulkUpload/AddCustomerLoanUploadDetails";
                //CustomerUploadResponse response = generalUtility.InvokePostHttpClient<CustomerUploadResponse, CustomerUploadAddRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("BulkCollection")]
        public ActionResult<CollectionBulkResponse> InsertInstallment([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/BulkUpload/BulkCollection";
                // CollectionBulkResponse response = generalUtility.InvokePostHttpClient<CollectionBulkResponse, CollectionBulkRequest>(request, Uri);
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
