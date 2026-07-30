using LMSAPI.V1.Models.Request;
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
    [Route("api/v1/Collection1")]
    public class Collection1Controller : Controller
    {
        [HttpGet("getLoanDetails")]
        public ActionResult<LoanDetailsResponse1> Get([FromQuery]LoanGetDataRequest1 loanGetDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetLoanDetails(loanGetDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }



        [HttpGet("getInstDetails")]
        public ActionResult<InstallmentDtlResponse> Get([FromQuery]CustomerGetRequest customerGetRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetCustomerDetails(customerGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetSettlementDtlForApproval")]
        public ActionResult<CollectionGetApprovalResponse> GetSettlementDtlForApproval([FromQuery]settlementApprovalgetRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetSettlementDtlForApproval(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("settlementApprovalRequest")]
        public ActionResult<SettlementResponse> post([FromBody]settlementRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.adddata(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("getsettlemtentdoc")]
        public ActionResult<settlemnetDocResponse> Get1([FromQuery]settlementDocRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.GetDoc(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("SettlementDtlApprovalPost")]
        public ActionResult<CollectionApprovalResponse> SettlementDtlApprovalPost([FromBody]settlementApprovalRequest request)
        {
            if (ModelState.IsValid)
            {
                CollectionManager1 collectionManager = new CollectionManager1();
                return Ok(collectionManager.SettlementDtlApprovalPost(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}

