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
    [Route("api/v1/CustomerPhoto")]
    [ApiController]
    public class CustomerPhotoController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("AddCustomerPhoto")]
        public ActionResult<CustomerPhotoResponse> AddCustomerPhoto([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerPhoto/AddCustomerPhoto";
                // CustomerPhotoResponse response = generalUtility.InvokePostHttpClient<CustomerPhotoResponse, CustomerPhotoRequest>(request, Uri);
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
