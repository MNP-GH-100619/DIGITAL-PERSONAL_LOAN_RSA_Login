using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/GetPayuDetails")]
    public class GetPayuDetailsController: Controller
    {
        LoginManager manager = new LoginManager();
        [HttpPost]
        public ActionResult<GetPayuResponse> getDocId([FromBody]PayuTransIdRequest request)
        {
            if (ModelState.IsValid)
            {
                GetPayuResponse response = manager.getPayuDetails(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPayuDetailsByStatusID")]
        public ActionResult<GetPayuResponse> get(defaultparam request)
        {
            if (ModelState.IsValid)
            {
                GetPayuResponse response = manager.getPayuDetailsByStatusID();
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPaymentModes")]
        public ActionResult<GetPaymentModeResponse> getpaymentmode(defaultparam request)
        {
            GSTcalculationDetails objgst = new GSTcalculationDetails();
            if (ModelState.IsValid)
            {
                GetPaymentModeResponse response = objgst.GtePaymentMode();
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
