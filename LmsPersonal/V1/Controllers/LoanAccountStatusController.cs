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

    [Route("api/v1/LoanAccountStatus")]
    [ApiController]
    public class LoanAccountStatusController : Controller
    {
        [HttpPost]
        public ActionResult<LoanAccountStatusResponse> Post([FromBody]LoanAccountStatusRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanAccountStatusManager Manager = new LoanAccountStatusManager();
                return Ok(Manager.AddLoanStatus(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("APPROVAL")]
        public ActionResult<ApprovalResponse> Post1([FromBody]ApprovalRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanAccountStatusManager Manager = new LoanAccountStatusManager();
                return Ok(Manager.addapprovaldata(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetRequestData")]
        public ActionResult<GetRequestDataResponse> get([FromBody]GetRequestDataRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanAccountStatusManager Manager = new LoanAccountStatusManager();
                return Ok(Manager.getdata(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetDasboardData")]
        public ActionResult<GetDashBoardDataResponse> getdata(GetDashBoardRequest Request)
        {
            if (ModelState.IsValid)
            {
                LoanAccountStatusManager Manager = new LoanAccountStatusManager();
                return Ok(Manager.getdatas(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




    }
}
