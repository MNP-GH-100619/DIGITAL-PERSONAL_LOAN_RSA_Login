using APIBaseClassLibrary.V1.Controllers;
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
    [Route("api/v1/Payment")]
    public class PaymentController : BaseController
    {
        [HttpGet("PaymentEmi")]
        public ActionResult<PaymentResponse> Get([FromQuery]PaymentRequest request)
        {
            if (ModelState.IsValid)
            {
                PaymentManager paymentManager = new PaymentManager();
                return Ok(paymentManager.isLastEmi(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("CheckBilling")]
        public ActionResult<BillingResponse> Get()
        {
            if (ModelState.IsValid)
            {
                PaymentManager paymentManager = new PaymentManager();
                return Ok(paymentManager.checkbilling());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }

}
