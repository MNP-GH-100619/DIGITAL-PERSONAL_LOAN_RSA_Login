using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LmsPersonal.V1.BLL;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/PaymentMode")]
    public class PayModeController:Controller
    {
        [HttpGet("getPaymentModes")]
        public ActionResult<PaymentModeResponse> Get(int flag, [FromQuery]GeneralRequest generalRequest)
        {
            if (ModelState.IsValid)
            {
                PaymentModeManager paymentModeManager = new PaymentModeManager();
                return Ok(paymentModeManager.GetPaymentModes(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
