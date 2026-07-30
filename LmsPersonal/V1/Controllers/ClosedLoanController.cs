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
    [Route("api/v1/ClosedLoan")]
    public class ClosedLoanController : Controller
    {
        [HttpGet("ClosedLoan")]
        public ActionResult<ClosedLoanResponse>ClosedLoan([FromQuery]ClosedLoanRequest Request)
        {
            if (ModelState.IsValid)
            {
                ClosedLoanManager closedManager = new ClosedLoanManager();
                return Ok(closedManager.ClosedLoan(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetLoanId")]
        public ActionResult<GetLoanIdResponse> Getdata([FromQuery]GetloanidRequest Request)
        {
            if (ModelState.IsValid)
            {
                ClosedLoanManager closedManager = new ClosedLoanManager();
                return Ok(closedManager.Get(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
