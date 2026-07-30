using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Route("api/v1/ClosedLoan")]
    [ApiController]
    public class ClosedLoanController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("ClosedLoan")]
        public ActionResult<ClosedLoanResponse> ClosedLoan([FromQuery]ClosedLoanRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string Start_Date1 = generalUtility.DecryptPassword(Request. Start_Date);
                string End_Date2 = generalUtility.DecryptPassword(Request. End_Date);


                string Uri = appConfiguration.BaseUrlGen + "v1/ClosedLoan/ClosedLoan?Start_Date=" + Start_Date1 + "&End_Date=" + End_Date2 +  "";
                // ClosedLoanResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<ClosedLoanResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

        [HttpGet("GetLoanId")]
        public ActionResult<GetLoanIdResponse> Get([FromQuery]GetloanidRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Cust_id1 = generalUtility.DecryptPassword(Request.Cust_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/ClosedLoan/GetLoanId?Cust_id=" + Cust_id1 + "";
                GetLoanIdResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetLoanIdResponse>(Uri, null);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
                //return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
