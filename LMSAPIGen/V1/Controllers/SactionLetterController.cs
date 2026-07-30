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
    [Route("api/v1/SactionLetter")]
    [ApiController]
    public class SactionLetterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("GetSactionLetterDetails")]
        public ActionResult<SactionLetterResponse> GetSactionLetterDetails([FromQuery]SactionLetterRequest request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(request. loan_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/SactionLetter/GetSactionLetterDetails?loan_id="+loan_id1+"";
                // SactionLetterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SactionLetterResponse>(Uri, null);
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
