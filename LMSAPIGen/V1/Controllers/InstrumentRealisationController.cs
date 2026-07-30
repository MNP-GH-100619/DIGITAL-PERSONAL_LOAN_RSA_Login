using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/InstrumentRealisation")]
    public class InstrumentRealisationController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getPendingClearanceList")]
        public ActionResult<InstrumentRealisationResponse> Get([FromQuery]PendingClearanceRequest pendingClearanceRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string FIRM_ID1 = generalUtility.DecryptPassword(pendingClearanceRequest. FIRM_ID);
                string LOAN_ID1 = generalUtility.DecryptPassword(pendingClearanceRequest. LOAN_ID);
                string PAYMENT_MODE_ID1 = generalUtility.DecryptPassword(pendingClearanceRequest. PAYMENT_MODE_ID);
                string Product_ID1 = generalUtility.DecryptPassword(pendingClearanceRequest. Product_ID);
                string RECEIPT_DATE1 = generalUtility.DecryptPassword(pendingClearanceRequest. RECEIPT_DATE);
                string SEARCH_DATA1 = generalUtility.DecryptPassword(pendingClearanceRequest. SEARCH_DATA);
                string SEARCH_TYPE1 = generalUtility.DecryptPassword(pendingClearanceRequest. SEARCH_TYPE);

                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentRealisation/getPendingClearanceList?FIRM_ID=" + Convert.ToInt32(FIRM_ID1) + "&PRODUCT_ID=" + Convert.ToInt32(Product_ID1) + "&LOAN_ID=" + LOAN_ID1+ "&RECEIPT_DATE=" +Convert.ToDateTime(RECEIPT_DATE1)+ "&PAYMENT_MODE_ID="+ Convert.ToInt32(PAYMENT_MODE_ID1)+ "&SEARCH_TYPE=" +SEARCH_TYPE1+ "&SEARCH_DATA=" +SEARCH_DATA1 + "";
                // InstrumentRealisationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstrumentRealisationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }     
        [HttpPost]
        public ActionResult<InstrumentRealisationResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentRealisation";
                //InstrumentRealisationResponse response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponse, InstrumentRealisationRequest>(instrumentRealisationRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("BulkRealisation")]
        public ActionResult<BulkRealisationResponse> Bulk([FromBody]EncryptedRequest Request)
        {

            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstrumentRealisation/BulkRealisation";
                //   BulkRealisationResponse response = generalUtility.InvokePostHttpClient<BulkRealisationResponse, InstrumentBulkRealisationRequest>(instrumentRealisationRequest, Uri);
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
