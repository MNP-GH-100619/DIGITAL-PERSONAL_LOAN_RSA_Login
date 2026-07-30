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
    [Produces("application/json")]
    [Route("api/v1/DueDateChange")]

   
    public class DueDateChangeController :Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet("getEMIDay")]
        public ActionResult<DueDateChangeResponse> Get([FromQuery]EMIDayGetRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                string FIRM_ID1 = generalUtility.DecryptPassword(eMIDayGetRequest. FIRM_ID);
                string Loan_ID1 = generalUtility.DecryptPassword(eMIDayGetRequest. Loan_ID);
                string Product_ID1 = generalUtility.DecryptPassword(eMIDayGetRequest. Product_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/getEMIDay?FIRM_ID=" +Convert.ToInt32(FIRM_ID1) + "&Product_ID=" +Convert.ToInt32(Product_ID1) + "&Loan_ID=" + Loan_ID1 + "";
                DueDateChangeResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeResponse>(Uri, null);
                //EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpPost("DueDateChangeGapDaysInterestDate")]
        public ActionResult<DueDateChangeGapDaysInterestResponse> DueDateChangeGapDaysInterestDate([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGapDaysInterestDate";
                // DueDateChangeGapDaysInterestResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysInterestResponse, DueDateChangeGapDaysRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpGet("DueDateChangeGetApproval")]
        public ActionResult<DueDateChangeGetApprovalResposponse> DueDateChangeGetApproval([FromQuery]DueDateChangeGetApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                string branch_id1 = generalUtility.DecryptPassword(request. branch_id);
                string firm_id1 = generalUtility.DecryptPassword(request. firm_id);
                string loan_id1 = generalUtility.DecryptPassword(request. loan_id);
                string product_id1 = generalUtility.DecryptPassword(request. product_id);
                string User_id1 = generalUtility.DecryptPassword(request. User_id);


                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGetApproval?firm_id=" + firm_id1 + "&product_id=" + product_id1 + "&branch_id=" + branch_id1 + "&User_id=" + User_id1 + "&loan_id=" + loan_id1 + "";
                // DueDateChangeGetApprovalResposponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeGetApprovalResposponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("GetDueDateChangeCancelApproval")]
        public ActionResult<DueDateChangeGetApprovalResposponse> GetDueDateChangeCancelApproval([FromQuery]DueDateChangeGetApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                string branch_id1 = generalUtility.DecryptPassword(request. branch_id);
                string firm_id1 = generalUtility.DecryptPassword(request. firm_id);
                string loan_id1 = generalUtility.DecryptPassword(request. loan_id);
                string product_id1 = generalUtility.DecryptPassword(request. product_id);
                string User_id1 = generalUtility.DecryptPassword(request. User_id);
                


                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/GetDueDateChangeCancelApproval?firm_id=" + firm_id1 + "&product_id=" + product_id1 + "&branch_id=" + branch_id1 + "&User_id=" + User_id1 + "&loan_id=" + loan_id1 + "";
               // DueDateChangeGetApprovalResposponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeGetApprovalResposponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("GetDueDateChangeCancelRequest")]
        public ActionResult<DueDateChangeGetApprovalResposponse> GetDueDateChangeCancelRequest([FromQuery]DueDateChangeGetApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                string branch_id1 = generalUtility.DecryptPassword(request.branch_id);
                string firm_id1 = generalUtility.DecryptPassword(request. firm_id);
                string loan_id1 = generalUtility.DecryptPassword(request. loan_id);
                string product_id1 = generalUtility.DecryptPassword(request. product_id);
                string User_id1 = generalUtility.DecryptPassword(request. User_id);

                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/GetDueDateChangeCancelRequest?firm_id=" + firm_id1 + "&product_id=" + product_id1 + "&branch_id=" + branch_id1 + "&User_id=" + User_id1 + "&loan_id=" + loan_id1 + "";
                // DueDateChangeGetApprovalResposponse response = generalUtility.InvokeGetHttpClientWithoutRequest<DueDateChangeGetApprovalResposponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("DueDateChangeGapDaysInterest")]
        public ActionResult<DueDateChangeGapDaysResponse> DueDateChangeGapDaysInterest([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangeGapDaysInterest";
                // DueDateChangeGapDaysResponse response = generalUtility.InvokePostHttpClient<DueDateChangeGapDaysResponse, DueDateChangeGapDaysRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DueDateChangePost")]
        public ActionResult<DueDateChangePostResponse> DueDateChangePost([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                 string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/DueDateChangePost";
                // DueDateChangePostResponse response = generalUtility.InvokePostHttpClient<DueDateChangePostResponse, DueDateChangePostRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetSchemeID")]
        public ActionResult<SchemeidResponse> GetScheme([FromQuery]SchemeidRequest Request)
        {
            if (ModelState.IsValid)
            {
                string loan_id1 = generalUtility.DecryptPassword(Request.LOAN_ID);

                string Uri = appConfiguration.BaseUrlGen + "v1/DueDateChange/GetSchemid?LOAN_ID="+ loan_id1 + "";
                // SchemeidResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<SchemeidResponse>(Uri, null);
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

