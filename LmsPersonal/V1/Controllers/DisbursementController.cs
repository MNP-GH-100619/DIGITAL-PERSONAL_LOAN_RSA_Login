using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Request;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Disbursement")]
    public class DisbursementController : Controller
    {
        [HttpPost("getDate")]
        public ActionResult<GetDateResponse> Get(defaultparam request)
        {           
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.getDateDetails());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("getCustomerDetails")]
        public ActionResult<CustomerDetailsResponse> Get([FromBody] CustomerGetRequest customerGetRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetCustomerDetails(customerGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerDetailsByLoanID")]
        public ActionResult<CustomerDetailsResponse> GetNewDetails([FromBody]CustomerGetRequest customerGetRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetCustomerDetailsByLoanID(customerGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getTypes")]
        public ActionResult<CollectionTypeResponse> Get(TypeRequest request)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetTypes(request.typeID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCollectionType")]
        public ActionResult<CollectionTypeResponse> Get([FromBody]getCollectionTypeRequest request)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetCollectionType(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanDetails")]
        public ActionResult<LoanDetailsResponse> Get([FromBody]LoanGetDataRequest loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetLoanDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getApplicationDetails")]
        public ActionResult<ApplicationDetailsResponse> Get([FromBody]ApplicationDetailsGetRequest applicationDetailsGetRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetApplicationDetails(applicationDetailsGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getSchemeDetails")]
        public ActionResult<SchemeDetailsResponse> Get([FromBody]SchemeGetDataRequest schemeGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetSchemeDetails(schemeGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getBankDetails")]
        public ActionResult<BankDetailsResponse> Get([FromBody]getCustDetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetBankDetails(request.custID));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]LoanConfirmationRequest loanConfirmationRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.AddLoanConfirmation(loanConfirmationRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("agreementDetails")]
        public ActionResult<AgreementResponse> GetAgreementDetails([FromBody]AgreementDataRequest agreementDataRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.GetAgreementDetails(agreementDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("LoanCancelRequest")]
        public ActionResult<LoanCancelDtlResponse> Post([FromBody]LoanCancelRequest objRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.LoanCancelDetails(objRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetLoanCancelDetails")]
        public ActionResult<LoanCancelDtlResponse> GetAgreementDetails()
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.getLoanCancelRequest());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("LoanCancelApproval")]
        public ActionResult<LoanCancelApprovalResponse> Post([FromBody]LoanCancelApprovalRequest objRequest)
        {
            if (ModelState.IsValid)
            {
                DisbursementManager disbursementManager = new DisbursementManager();
                return Ok(disbursementManager.LoanCancelApproval(objRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
