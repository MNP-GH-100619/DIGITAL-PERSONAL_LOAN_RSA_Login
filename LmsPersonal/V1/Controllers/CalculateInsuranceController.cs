using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Insurance")]
    public class CalculateInsuranceController : Controller
    {
        [HttpPost("getCalculateInsurance")]
        public ActionResult<InsuranceResponse> Get([FromBody]CalculateInsuranceRequest calculateInsuranceRequest)
        {
            if (ModelState.IsValid)
            {
                InsuranceBLL insuranceBLL = new InsuranceBLL();
                return Ok(insuranceBLL.GetCalculateInsurance(calculateInsuranceRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost]
        public ActionResult<InsurancePostResponse> Post([FromBody]InsuranceRequest insuranceRequest)
        {
            if (ModelState.IsValid)
            {
                InsuranceBLL insuranceBLL = new InsuranceBLL();
                return Ok(insuranceBLL.AddInsuranceDtls(insuranceRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
