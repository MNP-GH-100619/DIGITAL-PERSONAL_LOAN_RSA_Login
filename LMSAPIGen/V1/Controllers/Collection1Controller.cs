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
    [Route("api/v1/Collection1")]
    public class Collection1Controller :Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet("getLoanDetails")]
        public ActionResult<LoanDetailsResponse1> getLoanDetails([FromQuery]LoanGetDataRequest1 loanGetDataRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string FIRM_ID1 = generalUtility.DecryptPassword(loanGetDataRequest. FIRM_ID);
                string LOAN_ID1 = generalUtility.DecryptPassword(loanGetDataRequest. LOAN_ID);
                string Product_ID1 = generalUtility.DecryptPassword(loanGetDataRequest.  Product_ID);
                string TYPE_ID1 = generalUtility.DecryptPassword(loanGetDataRequest. TYPE_ID);
                string valueDt1 = generalUtility.DecryptPassword(loanGetDataRequest. valueDt);


                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getLoanDetails?FIRM_ID=" + FIRM_ID1 + "&Product_ID=" + Product_ID1 + "&LOAN_ID=" + LOAN_ID1 + "&TYPE_ID=" + TYPE_ID1 + "&valueDt=" + valueDt1 + "";
               // LoanDetailsResponse1 response = generalUtility.InvokeGetHttpClientWithoutRequest<LoanDetailsResponse1>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getInstDetails")]
        public ActionResult<InstallmentDtlResponse> Get([FromQuery]CustomerGetRequest customerGetRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                 string loginid1 = generalUtility.DecryptPassword(customerGetRequest.LOGIN_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getInstDetails?LOGIN_ID=" + loginid1 + "&PRODUCT_ID=" + "";
                InstallmentDtlResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentDtlResponse>(Uri, null);
                // EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("settlementApprovalRequest")]
        public ActionResult<SettlementResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/settlementApprovalRequest";
                // SettlementResponse response = generalUtility.InvokePostHttpClient<SettlementResponse, settlementRequest>(Request, Uri);
                // CollectionReversalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionReversalResponse>(Uri, null);

                
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getsettlemtentdoc")]
        public ActionResult<settlemnetDocResponse> Get([FromQuery]settlementDocRequest customerGetRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(customerGetRequest. loan_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/getsettlemtentdoc?loan_id=" + loan_id1+"";
               // settlemnetDocResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<settlemnetDocResponse>(Uri, null);
                 
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementDtlApprovalPost")]
        public ActionResult<CollectionApprovalResponse> Post1([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/SettlementDtlApprovalPost";
                // CollectionApprovalResponse response = generalUtility.InvokePostHttpClient<CollectionApprovalResponse, settlementApprovalRequest>(Request, Uri);
                // CollectionReversalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionReversalResponse>(Uri, null);

                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetSettlementDtlForApproval")]
        public ActionResult<CollectionGetApprovalResponse> Get1([FromQuery]settlementApprovalgetRequest customerGetRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                 string loan_id1 = generalUtility.DecryptPassword(customerGetRequest. loan_id);
                string Product_id1 = generalUtility.DecryptPassword(customerGetRequest. Product_id);
                string firm_id1 = generalUtility.DecryptPassword(customerGetRequest.firm_id);
                string branch_id1 = generalUtility.DecryptPassword(customerGetRequest. branch_id);


                string Uri = appConfiguration.BaseUrlGen + "v1/Collection1/GetSettlementDtlForApproval?loan_id=" + loan_id1 + "&Product_id="+Product_id1+ "&firm_id="+firm_id1+ "&branch_id="+branch_id1+"";
                //CollectionGetApprovalResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<CollectionGetApprovalResponse>(Uri, null);
                // EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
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

