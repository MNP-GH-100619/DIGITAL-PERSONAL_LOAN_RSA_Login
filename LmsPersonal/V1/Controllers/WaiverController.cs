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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class WaiverController : ControllerBase
    {
        [HttpGet("GetWaiverDetailsForEntry")]
        public ActionResult<WaiverEntryResponse> GetWaiverDetailsForEntry([FromQuery]WaiverEntryRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverDetailsForEntry(waiveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCustomer")]
        public ActionResult<WaiverResponse> GetCustomersForWaiverApproval([FromQuery]WaiverCustRequest waivecRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetCustomersForWaiverApproval(waivecRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetWaiverDetails")]
        public ActionResult<WaiverResponse> GetWaiverDetailsForApproval([FromQuery]WaiverRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverDetailsForApproval(waiveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("WaiverApproval")]
        public ActionResult<WaiverResponse> Post([FromBody]WaiverPaymentRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();

                return Ok(waiveManager.AddWaiverPayment(waiveRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetBranch")]
        public ActionResult<WaiverResponse> GetBranchListForWaiverApproval([FromQuery]WaiverBranchRequest waivebrRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetWaiverBranchList(waivebrRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PostWaiverDetails")]
        public ActionResult<WaiverPostResponse> PostWaiverDetails([FromBody]waiverpostRequest waiveRequest)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.PostWaiverDetails(waiveRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCommonReason")]
        public ActionResult<ReasonResponse> GetCommonReason([FromQuery]CommonReasonRequest request)
        {
            if (ModelState.IsValid)
            {
                WaiverManager waiveManager = new WaiverManager();
                return Ok(waiveManager.GetCommonReason(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
