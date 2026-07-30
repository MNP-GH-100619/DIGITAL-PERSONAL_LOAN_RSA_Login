using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/AgreementSave")]
    public class AgreementSaveController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost]
        public ActionResult<AgreementSaveResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave";
                // AgreementSaveResponse response = generalUtility.InvokePostHttpClient<AgreementSaveResponse, AgreementSaveRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetDetails")]
        public ActionResult<EsignDocSaveResponse> getDocId([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/GetDetails";
                //EsignDocSaveResponse response = generalUtility.InvokePostHttpClient<EsignDocSaveResponse, GetAllDocumentDetails>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("All")]
        public ActionResult<EsignDocSaveResponse> getAllDocId([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/All";
                // EsignDocSaveResponse response = generalUtility.InvokePostHttpClient<EsignDocSaveResponse, defaultparam>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("update")]
        public ActionResult<EsignDocSaveResponse> Update([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/update";
                //EsignDocSaveResponse response = generalUtility.InvokePostHttpClient<EsignDocSaveResponse, GetDocumentDetails>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("languageDetails")]
        public ActionResult<getLanguageDetailsResponse> getlanguageDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/languageDetails";
                // getLanguageDetailsResponse response = generalUtility.InvokePostHttpClient<getLanguageDetailsResponse, defaultparam>(request,Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("getTenure")]
        public ActionResult<getLoanTenureResponse> getTenure([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/getTenure";
                // getLoanTenureResponse response = generalUtility.InvokePostHttpClient<getLoanTenureResponse, LoanIdrequest>(loanID, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanDtls")]
        public ActionResult<getLoanDetailsRespose> getLoandtl([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/LoanDtls";
                // getLoanDetailsRespose response = generalUtility.InvokePostHttpClient<getLoanDetailsRespose, getLoanIdDetails>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanData")]
        public ActionResult<LoanSearchResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {

                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/getLoanData";
                //LoanSearchResponse response = generalUtility.InvokePostHttpClient<LoanSearchResponse, LoanSearchRequest>(loanSearchRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AgreementStatus")]
        public ActionResult<Agreement_Status_Response> add([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementSave/AgreementStatus";
                // Agreement_Status_Response response = generalUtility.InvokePostHttpClient<Agreement_Status_Response, Agreement_Status_Request>(Request, Uri);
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
