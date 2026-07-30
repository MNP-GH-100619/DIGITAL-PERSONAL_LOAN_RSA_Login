using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;

using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/AgreementSave")]
    public class AgreementSaveController:Controller
    {
        AgreementSaveManager manager = new AgreementSaveManager();
        [HttpPost]
        public ActionResult<AgreementSaveResponse> Post([FromBody]AgreementSaveRequest request)
        {
            if (ModelState.IsValid)
            {
                AgreementSaveResponse disbursementInitiateResponse = manager.SaveAgreement(request);
                return Ok(disbursementInitiateResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("GetDetails")]
        public ActionResult<EsignDocSaveResponse> getDocId([FromBody]GetAllDocumentDetails request)
        {
            if (ModelState.IsValid)
            {
                EsignDocSaveResponse disbursementInitiateResponse = manager.GetDetails(request);
                return Ok(disbursementInitiateResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("All")]
        public ActionResult<EsignDocSaveResponse> getAllDocId()
        {
            if (ModelState.IsValid)
            {
                EsignDocSaveResponse disbursementInitiateResponse = manager.GetAllDetails();
                return Ok(disbursementInitiateResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpPost("update")]
        public ActionResult<EsignDocSaveResponse> Update([FromBody]GetDocumentDetails request)
        {
            if (ModelState.IsValid)
            {
                EsignDocSaveResponse disbursementInitiateResponse = manager.Update(request);
                return Ok(disbursementInitiateResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("languageDetails")]
        public ActionResult<getLanguageDetailsResponse> getlanguageDetails(defaultparam request)
        {
            if (ModelState.IsValid)
            {
                getLanguageDetailsResponse Response = manager.getLanguageDetails();
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("getTenure")]
        public ActionResult<getLoanTenureResponse> getTenure(LoanIdrequest loanID)
        {
            if (ModelState.IsValid)
            {
                getLoanTenureResponse Response = manager.getTenure(loanID);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("LoanDtls")]
        public ActionResult<getLoanDetailsRespose> getLoandtl([FromBody]getLoanIdDetails request)
        {
            if (ModelState.IsValid)
            {
                getLoanDetailsRespose response = manager.getLoanDtl(request);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanData")]
        public ActionResult<LoanSearchResponse> Get([FromBody]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                AgreementSaveManager agreementSaveManager = new AgreementSaveManager();
                return Ok(agreementSaveManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AgreementStatus")]
        public ActionResult<Agreement_Status_Response> addstatus([FromBody]Agreement_Status_Request Request)
        {
            if (ModelState.IsValid)
            {
                AgreementSaveManager agreementSaveManager = new AgreementSaveManager();
                return Ok(agreementSaveManager.updatestatus(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
