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
    [Route("api/v1/EnachBulkUpload")]
    [ApiController]
    public class EnachBulkUploadController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("EnachBulkUpload")]
        public ActionResult<EnachBulkUploadResponse> EnachBulkUpload([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/EnachBulkUpload/EnachBulkUpload";
                // EnachBulkUploadResponse response = generalUtility.InvokePostHttpClient<EnachBulkUploadResponse, EnachBulkUploadRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EnachDuplicationCheck")]
        public ActionResult<EnachDuplicationResponse> EnachDuplicationcheck([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/EnachBulkUpload/EnachDuplicationCheck";
                // EnachDuplicationResponse response = generalUtility.InvokePostHttpClient<EnachDuplicationResponse, EnachDuplicationRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("EnachDuplicationInsert")]
        public ActionResult<EnachDuplicationinsertResponse> EnachDuplicationInsert([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/EnachBulkUpload/EnachDuplicationInsert";
                //EnachDuplicationinsertResponse response = generalUtility.InvokePostHttpClient<EnachDuplicationinsertResponse, EnachDuplicationRequestinsert>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EnachDuplicationReport")]
        public ActionResult<EnachDuplicationReportResponse> EnachDuplicationReport([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/EnachBulkUpload/EnachDuplicationReport";
                //  EnachDuplicationReportResponse response = generalUtility.InvokePostHttpClient<EnachDuplicationReportResponse, EnachDuplicationReportRequest>(request, Uri);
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
