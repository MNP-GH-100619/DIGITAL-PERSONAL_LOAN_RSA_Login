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

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/InstallmentCollection")]
    public class InstCollectionController : Controller
    {
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]InstCollectionRequest instCollectionRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.AddInstCollection(instCollectionRequest));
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
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetLoanDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustomerPhone")]
        public ActionResult<LoanDetailsResponse> Get([FromBody] getCustDetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetCustomerPhoneNo(request.custID));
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
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getSearchData")]
        public ActionResult<CommonMasterReponse> Get(defaultparam request)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetSearchData());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getPaymentModes")]
        public ActionResult<PaymentModeResponse> Get([FromBody]getPaymentModesRequest request)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetPaymentModes(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getSubAccountDetails")]
        public ActionResult<SubAccountSearchResponse> Get([FromBody]SubAccountSearchRequest subAccountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.GetSubAccountList(subAccountSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("InstCollectionBranch")]
        public ActionResult<InstCollectionResponse> AddInstCollectionBranch([FromBody]InstCollectionRequest instCollectionRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.AddInstCollectionBranch(instCollectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getallLoanDetails")]
        public ActionResult<LoanSearchResponse> getallLoanDetails([FromBody]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                InstCollectionManager instCollectionManager = new InstCollectionManager();
                return Ok(instCollectionManager.getallLoanDetails(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
