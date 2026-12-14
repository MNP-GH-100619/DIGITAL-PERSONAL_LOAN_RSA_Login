using APIBaseClassLibrary.V1.Controllers;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    
    [Route("api/v1/Payment")]
    public class PaymentController : BaseController
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("PaymentEmi")]
        public ActionResult<PaymentResponse> Get([FromQuery]PaymentRequest paymentRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Payment/PaymentEmi?loan_id=" + paymentRequest.loan_id + "";
                PaymentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PaymentResponse>(Uri, null);
                return Ok(response);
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
                string Uri = appConfiguration.BaseUrlGen + "v1/Payment/CheckBilling";
                PaymentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<PaymentResponse>(Uri, null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

    }
}
