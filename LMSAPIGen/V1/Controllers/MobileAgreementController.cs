using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [Route("api/v1/MobileAgreement")]
    [ApiController]
    public class MobileAgreementController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("MobileAgreement")]
        public ActionResult<MobileAgreementResponse> MobileAgreement([FromBody]MobileAgreementRequest request)
        {
            if (ModelState.IsValid)
            {

                string Uri = appConfiguration.BaseUrlGen + "v1/MobileAgreement/MobileAgreementdtls";
                MobileAgreementResponse response = generalUtility.InvokePostHttpClient<MobileAgreementResponse, MobileAgreementRequest>(request, Uri);
                return Ok(response);

            }

            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}

