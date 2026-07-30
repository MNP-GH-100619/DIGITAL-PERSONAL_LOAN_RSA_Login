
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
   // [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]

    public class GstDetailsController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        public ActionResult<GSTDetailsResponse> Post([FromBody] GSTCalculationRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string cust_id = generalUtility.DecryptPassword(Request.CustId);
                string paymode=generalUtility.DecryptPassword(Request.paymode);
                string amount = generalUtility.DecryptPassword(Request.Amount);
                GSTCalculationRequest1 mrequest= new GSTCalculationRequest1();
                mrequest.CustId = Convert.ToInt64(cust_id);
                mrequest.paymode = paymode;
                mrequest.Amount = Convert.ToInt64(Convert.ToDouble(amount));

                string Uri = appConfiguration.BaseUrlGen + "v1/GstCalculations";
                 GSTDetailsResponse response = generalUtility.InvokePostHttpClient<GSTDetailsResponse, GSTCalculationRequest1>(mrequest, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
