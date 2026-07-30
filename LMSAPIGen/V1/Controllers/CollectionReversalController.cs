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

    //[TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/CollectionReversal")]
    public class CollectionReversalController : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();

        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        //EncryptedResponse nwresponse = new EncryptedResponse();
        [HttpGet("getCollectionData")]
        public ActionResult<CollectionDResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                string Loan_ID1 = generalUtility.DecryptPassword(loanDataRequest.Loan_ID );
                string FIRM_ID1 = generalUtility.DecryptPassword(loanDataRequest. FIRM_ID);
                string Product_ID1 = generalUtility.DecryptPassword(loanDataRequest. Product_ID);
                string BRANCH_ID1 = generalUtility.DecryptPassword(loanDataRequest. BRANCH_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversal/getCollectionData?Loan_ID=" + Loan_ID1 + "&FIRM_ID=" +Convert.ToInt32(FIRM_ID1) + "&Product_ID=" +Convert.ToInt32(Product_ID1) + "&Branch_id=" +Convert.ToInt32(BRANCH_ID1) + "";
                // CollectionDResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionDResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<CollectionReversalResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversal";
               // CollectionReversalResponse response = generalUtility.InvokePostHttpClient<CollectionReversalResponse, CollectionReversalRequest>(Request, Uri);
                // CollectionReversalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionReversalResponse>(Uri, null);

                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DocumentUpload")]
        public ActionResult<CollectionReversalDocUploadResponse> Postt([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversal/DocumentUpload";
               // CollectionReversalDocUploadResponse response = generalUtility.InvokePostHttpClient<CollectionReversalDocUploadResponse, collectionReversalDocUploadRequest>(Request, Uri);
                // CollectionReversalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionReversalResponse>(Uri, null);

                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getCollectionReversalAttachment")]
        public ActionResult<GetCollectionReversalDocUploadResponse> Get([FromQuery]GetcollectionReversalDocUploadRequest loanDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(loanDataRequest. loan_id);
                string trans_id1 = generalUtility.DecryptPassword(loanDataRequest. trans_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/CollectionReversal/getCollectionReversalAttachment?Loan_ID=" + loan_id1+ "&trans_id="+ trans_id1+"";
                // GetCollectionReversalDocUploadResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCollectionReversalDocUploadResponse>(Uri, null);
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
