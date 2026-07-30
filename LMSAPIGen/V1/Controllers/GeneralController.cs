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
    [Produces("application/json")]
    [Route("api/v1/GeneralController")]
    [ApiController]
    public class GeneralController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet]
        public ActionResult<CommonMasterReponse> Get([FromQuery]CommonMasterRequests _commonMasterRequests)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string COMMON_DATA_TYPE_ID1 = generalUtility.DecryptPassword(_commonMasterRequests. COMMON_DATA_TYPE_ID);
                string FIRM_ID1 = generalUtility.DecryptPassword(_commonMasterRequests. FIRM_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/GeneralController?FIRM_ID=" +Convert.ToInt32(FIRM_ID1)+ "&COMMON_DATA_TYPE_ID=" +Convert.ToInt32( COMMON_DATA_TYPE_ID1)+"";
                // CommonMasterReponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CommonMasterReponse>(Uri, null);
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
