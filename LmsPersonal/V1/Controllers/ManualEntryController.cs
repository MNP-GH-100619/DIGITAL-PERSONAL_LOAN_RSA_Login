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
    [Route("api/v1/ManualEntry")]
    public class ManualEntryController : Controller
    {     
        [HttpPost("getLoanDetails")]
        public ActionResult<LoanSearchResponse> Get([FromBody]LoanSearchRequest loanSearchRequest)
        {
            if (ModelState.IsValid)
            {
                ManualEntryManager manualEntryManager = new ManualEntryManager();
                return Ok(manualEntryManager.GetLoanData(loanSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCommonData")]
        public ActionResult<CommonMasterReponse> Get([FromBody]CommonMasterRequest commonMasterRequest)
        {
            if (ModelState.IsValid)
            {
                ManualEntryManager manualEntryManager = new ManualEntryManager();
                return Ok(manualEntryManager.GetCommonMasterData(commonMasterRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getAccountDetails")]
        public ActionResult<AccountSearchResponse> Get([FromBody]AccountSearchRequest accountSearchRequest)
        {
            if (ModelState.IsValid)
            {
                ManualEntryManager manualEntryManager = new ManualEntryManager();
                return Ok(manualEntryManager.GetAccountList(accountSearchRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]ManualEntryRequest manualEntryRequest)
        {
            if (ModelState.IsValid)
            {
                ManualEntryManager manualEntryManager = new ManualEntryManager();
                return Ok(manualEntryManager.AddManualEntry(manualEntryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddManualEntryData")]
        public ActionResult<InstCollectionResponses> Post([FromBody]ManualEntryDataRequest manualEntryRequest)
        {
            if (ModelState.IsValid)
            {
                ManualEntryManager manualEntryManager = new ManualEntryManager();
                return Ok(manualEntryManager.AddManualEntryData(manualEntryRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
