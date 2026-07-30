using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using Microsoft.Extensions.Configuration;
using GlobalLibrary;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{
  //  [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class PayuUpdateController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<PayuUpdateResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/PayuUpdate/getPayuUpdate";
                // PayuUpdateResponse response = generalUtility.InvokePostHttpClient<PayuUpdateResponse, PayuUpdateRequest>(payuUpdateRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
