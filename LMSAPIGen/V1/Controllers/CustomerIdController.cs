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
    [Produces("application/json")]
    [Route("api/v1/[Controller]")]
    public class CustomerIdController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("GetCustomerId")]
        public ActionResult<Customer_Phone_Response> Post([FromBody] Customer_Phone_Request Request)
        {
            if (ModelState.IsValid)
            {
                // string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CustomerId/GetCustomerId";
                Customer_Phone_Response response = generalUtility.InvokePostHttpClient<Customer_Phone_Response, Customer_Phone_Request>(Request, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}       
