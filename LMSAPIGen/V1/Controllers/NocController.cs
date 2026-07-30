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
    [Route("api/v1/Noc")]
    [ApiController]
    public class NocController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("GetNocDetails")]
        public ActionResult<NocResponse> GetNocDetails([FromQuery]NocRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string LOAN_ID1 = generalUtility.DecryptPassword(Request. LOAN_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/Noc/GetNocDetails?LOAN_ID=" + LOAN_ID1 + "";
                //  NocResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<NocResponse>(Uri, null);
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
