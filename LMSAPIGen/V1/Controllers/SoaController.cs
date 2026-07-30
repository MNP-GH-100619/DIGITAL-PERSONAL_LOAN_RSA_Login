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
    [Route("api/v1/Soa")]
    [ApiController]
    public class SoaController : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("GetSoaDetails")]
        public ActionResult<SoaResponse> GetSoaDetails([FromQuery]SoaRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(Request. loan_id);
                string Uri = appConfiguration.BaseUrlGen + "v1/Soa/GetSoaDetails?loan_id="+Convert.ToInt32(loan_id1)+"";
                // SoaResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SoaResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("GetBounceCharge")]
        public ActionResult<BounceChargeResponse> GetBounceCharge([FromQuery]BounceChargeRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(Request.loan_id);
                string Uri = appConfiguration.BaseUrlGen + "v1/Soa/GetBounceCharge?loan_id=" + loan_id1 + "";
                // BounceChargeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<BounceChargeResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpPost("GetChargeDetails")]
        public ActionResult<GetChargeDtlResponse> GetChargeDetails([FromBody] GetChargeDtlRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string loanid = generalUtility.DecryptPassword(Request.LOAN_ID);
                GetChargeDtlRequest marequest = new GetChargeDtlRequest();

                marequest.LOAN_ID = loanid;
               

                string Uri = appConfiguration.BaseUrlGen + "v1/Soa/GetChargeDetails";
                GetChargeDtlResponse response = generalUtility.InvokePostHttpClient<GetChargeDtlResponse, GetChargeDtlRequest>(marequest, Uri);
                // EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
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
