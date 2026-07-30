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
using LMSAPI.V1.TokenManager;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/PayUIntegrationAPI")]
    public class PayUIntegrationController : Controller
    {
        PayUTokenManager manager = new PayUTokenManager();
        [HttpGet("GetHashValue")]
        public ActionResult<PayUIntegrationResponse> GetHashValue(string str)
        {
            if (ModelState.IsValid)
            {
                ComputeSHA512Response response = new ComputeSHA512Response();
                string res = manager.ComputeSHA512(str);
                response.hash = res;
                return (Ok(response));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
