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
    [TokenValidator]
    [Route("api/v1/Insurance1")]
    [ApiController]
    public class Insurance1Controller : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("InsuranceDetails")]
        public ActionResult<Insurance1Response> InsuranceDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/Insurance1/InsuranceDetails";
                // Insurance1Response response = generalUtility.InvokePostHttpClient<Insurance1Response, Insurance1Request>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetInsuranceDetails")]
        public ActionResult<GetInsuranceResponse> GetInsuranceDetails()
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Insurance1/GetInsuranceDetails";
                // GetInsuranceResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetInsuranceResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
