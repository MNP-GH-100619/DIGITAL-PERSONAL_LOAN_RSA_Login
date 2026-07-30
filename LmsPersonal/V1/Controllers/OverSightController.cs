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
    [Route("api/v1/OverSight")]
    public class OverSightController : Controller
    {
        OverSightManager manager = new OverSightManager();
        
        [HttpGet("GetDashboardDetails")]
        public ActionResult<GetDashboardDetailsResponse> GetDashboardDetails([FromQuery]GetDashboardDetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                GetDashboardDetailsResponse Response = manager.GetDashboardDetails(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDashboardDetailsByLoanNo")]
        public ActionResult<GetDashboardDetailsByLoanNoResponse> GetDashboardDetailsByLoanNo([FromQuery]GetDashboardDetailsByLoanNoRequest request)
        {
            if (ModelState.IsValid)
            {
                GetDashboardDetailsByLoanNoResponse Response = manager.GetDashboardDetailsByLoanNo(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateOverSightVerifyDtls")]
        public ActionResult<OverSightResponse> UpdateOverSightVerifyDtls([FromBody]UpdateOverSightVerifyDtlsRequest Request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.UpdateOverSightVerifyDtls(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateOverSightDocuments")]
        public ActionResult<OverSightResponse> UpdateOverSightDocuments([FromBody]UpdateOverSightDocumentsRequest request)
        {
            if (ModelState.IsValid)
            {
                return Ok(manager.UpdateOverSightDocuments(request));
            }
            else
            {
                return BadRequest(ModelState);
            }


        }


    }
}