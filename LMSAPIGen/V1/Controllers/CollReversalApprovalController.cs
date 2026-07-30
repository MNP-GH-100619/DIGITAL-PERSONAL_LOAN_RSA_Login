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
    [Route("api/v1/CollReversalApproval")]
    public class CollReversalApprovalController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getCollRequestData")]
        public ActionResult<CollRequestDataResponse> Get([FromQuery]CollRequestDataRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string UserId1 = generalUtility.DecryptPassword(Request.UserId );
                string Product_ID1 = generalUtility.DecryptPassword(Request. Product_ID);
                string FunctionID1 = generalUtility.DecryptPassword(Request. FunctionID);
                string FIRM_ID1 = generalUtility.DecryptPassword(Request. FIRM_ID);
                string BRANCH_ID1 = generalUtility.DecryptPassword(Request. BRANCH_ID);


                string Uri = appConfiguration.BaseUrlGen + "v1/CollReversalApproval/getCollRequestData?FIRM_ID=" +Convert.ToInt32(FIRM_ID1) + "&Product_ID="+Convert.ToInt32(Product_ID1)+ "&BRANCH_ID="+Convert.ToInt32(BRANCH_ID1)+ "&UserId="+UserId1+ "&FunctionID="+Convert.ToInt32(FunctionID1)+"";
                //CollRequestDataResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollRequestDataResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<LoanClosureApprovalResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/CollReversalApproval";
               // LoanClosureApprovalResponse response = generalUtility.InvokePostHttpClient<LoanClosureApprovalResponse, CollReversalApprovalRequest>(Request, Uri);
                // CollectionReversalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionReversalResponse>(Uri, null);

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
