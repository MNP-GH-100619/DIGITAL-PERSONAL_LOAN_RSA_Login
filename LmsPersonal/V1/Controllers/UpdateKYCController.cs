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
    [Route("api/v1/UpdateKYC")]
    public class UpdateKYCController : Controller
    {
        [HttpPost("UpdateCustomerKycDtls")]
        public ActionResult<UpdateKYCResponse> UpdateCustomerKycDtls([FromBody]UpdateKYCRequest Request)
        {
            if (ModelState.IsValid)
            {
                UpdateKYCManager customermgr = new UpdateKYCManager();
                return Ok(customermgr.UpdateCustomerKycDtls(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("KYCReport")]
        public ActionResult<KYCReportResponse> GetReportsUser1([FromQuery]KYCReportRequest Request)
        {
            if (ModelState.IsValid)
            {
                UpdateKYCManager customermgr = new UpdateKYCManager();
                KYCReportResponse Response = customermgr.Getreport(Request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("KYCReportPhoto")]
        public ActionResult<KYCReportPhotoResponse> GetReports([FromQuery]KycReportPhotoRequest Request)
        {
            if (ModelState.IsValid)
            {
                UpdateKYCManager customermgr = new UpdateKYCManager();
                KYCReportPhotoResponse Response = customermgr.Getphotoreport(Request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("ThridPartyPLINFO")]
        public ActionResult<ThirdPartyInfoResponse> GetData()
        {
            if (ModelState.IsValid)
            {
                UpdateKYCManager customermgr = new UpdateKYCManager();
                ThirdPartyInfoResponse Response = customermgr.Getpldata();
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}