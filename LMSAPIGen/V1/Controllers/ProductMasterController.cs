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
    [Route("api/v1/Products")]
    [ApiController]
    public class ProductMasterController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet]
        public ActionResult<ProductMasterResponse> Get(int flag, [FromQuery]FirmRequest1 firmRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string FIRM_ID1 = generalUtility.DecryptPassword(firmRequest. FIRM_ID);
                string ProductID1 = generalUtility.DecryptPassword(firmRequest. ProductID);
                int ProductID = Convert.ToInt32(ProductID1);

                string Uri = appConfiguration.BaseUrlGen + "v1/Products?flag=" + flag + "&FIRM_ID=" + Convert.ToInt32(FIRM_ID1) + "";
                //  ProductMasterResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ProductMasterResponse>(Uri, null);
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
