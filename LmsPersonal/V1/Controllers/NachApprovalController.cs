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
    [Route("api/v1/NachApproval")]
    public class NachApprovalController : Controller
    {
        [HttpPost("GetNachApproval")]
        public ActionResult<NachApprovalResponse> Get([FromBody]NachApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                NachApprovalManager nachApprovalManager = new NachApprovalManager();
                return Ok(nachApprovalManager.GetNachApproval(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("NachApprovalUpdate")]
        public ActionResult<NachApprovalUpdateResponse> NachApprovalUpdate([FromBody]NachApprovalUpdateRequest request)
        {
            if (ModelState.IsValid)
            {
                NachApprovalManager nachApprovalManager = new NachApprovalManager();
                return Ok(nachApprovalManager.NachApprovalUpdate(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("NachApprovalLoad")]
        public ActionResult<NachApprovalLoadResponse> NachApprovalLoad([FromBody]NachApprovalLoad request)
        {
            if (ModelState.IsValid)
            {
                NachApprovalManager nachApprovalManager = new NachApprovalManager();
                return Ok(nachApprovalManager.GetNachApprovalLoad(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
