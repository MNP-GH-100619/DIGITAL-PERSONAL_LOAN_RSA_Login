using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/EnachBulkUpload")]
    public class EnachBulkUploadController : Controller
    {
        EnachBulkUploadManager manager = new EnachBulkUploadManager();
        [HttpPost("EnachBulkUpload")]
        public ActionResult<EnachBulkUploadResponse> EnachBulkUpload([FromBody]EnachBulkUploadRequest request)
        {
            if (ModelState.IsValid)
            {
                EnachBulkUploadResponse Response = manager.EnachBulkUpload(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EnachDuplicationCheck")]
        public ActionResult<EnachDuplicationResponse> EnachDuplicationcheck([FromBody]EnachDuplicationRequest request)
        {
            if (ModelState.IsValid)
            {
                EnachDuplicationResponse Response = manager.EnachBulkDuplication(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("EnachDuplicationInsert")]
        public ActionResult<EnachDuplicationinsertResponse> EnachDuplicationInsert([FromBody]EnachDuplicationRequestinsert request)
        {
            if (ModelState.IsValid)
            {
                EnachDuplicationinsertResponse Response = manager.EnachBulkDuplicationinsert(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("EnachDuplicationReport")]
        public ActionResult<EnachDuplicationReportResponse> EnachDuplicationReport([FromBody]EnachDuplicationReportRequest request)
        {
            if (ModelState.IsValid)
            {
                EnachDuplicationReportResponse Response = manager.EnachBulkDuplicationReport(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
