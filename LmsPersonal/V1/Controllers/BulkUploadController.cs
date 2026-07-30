using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using LmsPersonal.V1.BLL;
using LMSAPI.V1.Models.Request;

namespace LmsPersonal.V1.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    public class BulkUploadController : Controller
    {
        BulkUploadManager manager = new BulkUploadManager();
        [HttpPost("CustomerDetailsUpload")]
        public ActionResult<CustomerUploadResponse> CustomerDetailsUpload([FromBody]CustomerUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                CustomerUploadResponse Response = manager.CustomerDetailsUpload(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerLoanUploadDetailsForApproval")]
        public ActionResult<CustomerUploadResponse> getCustomerLoanUploadDetailsForApproval([FromBody]getCustomerLoanUploadApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.getCustomerLoanUploadDetailsForApproval(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerLoanUploadDetails")]
        public ActionResult<CustomerUploadResponse> getCustomerLoanUploadDetails([FromBody]getCustomerLoanUploadRequest request)
        {
            if (ModelState.IsValid)
            {                
                return Ok(manager.getCustomerLoanUploadDetails(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddCustomerLoanUploadDetails")]
        public ActionResult<CustomerUploadResponse> AddCustomerLoanUploadDetails([FromBody]CustomerUploadAddRequest request)
        {
            if (ModelState.IsValid)
            {
                CustomerUploadResponse Response = manager.AddCustomerLoanUploadDetails(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("BulkCollection")]
        public ActionResult<CollectionBulkResponse> InsertInstallment([FromBody]CollectionBulkRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionBulkResponse Response = manager.BulkInstallment(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpPost]
        //public ActionResult<ChargeBulkUploadResponse> Post([FromBody]ChargeBulkUploadRequest request)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ChargeBulkUploadResponse Response = manager.ChargeBulkUpload(request);
        //        return Ok(Response);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }

}
