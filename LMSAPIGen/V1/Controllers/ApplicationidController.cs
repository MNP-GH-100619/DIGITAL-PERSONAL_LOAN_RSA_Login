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
    //[TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/applicationid")]
    public class ApplicationidController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("GetApplicationid")]
        public ActionResult<GetApplicationidResponse> GetApplicationid([FromQuery]GetApplicationidRequest _getApplicationidRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(_getApplicationidRequest. loan_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/applicationid/GetApplicationid?loan_id=" +loan_id1 + "";
                // GetApplicationidResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetApplicationidResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpPost("FetchTenure")]
        public ActionResult<FetchTenureNewResponce> FetchInterestRate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string uri = appConfiguration.BaseUrlGen + "v1/applicationid/FetchTenure";
                //FetchTenureNewResponce responce = generalUtility.InvokePostHttpClient<FetchTenureNewResponce, FetchTenureNewRequest>(request, uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }



        }

    }
}
