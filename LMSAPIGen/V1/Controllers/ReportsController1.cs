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
    [Route("api/v1/Reports1")]
    public class ReportsController1 : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("GetReportsUser1")]
        public ActionResult<GetReportResponse1> GetReportsUser1([FromQuery]GetReportRequest1 Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string FirmID1 = generalUtility.DecryptPassword(Request. FirmID);
                string ProductID1 = generalUtility.DecryptPassword(Request. ProductID);
                string UserID1 = generalUtility.DecryptPassword(Request. UserID);

                string Uri = appConfiguration.BaseUrlGen + "v1/Reports1/GetReportsUser1?FirmID=" + Convert.ToInt32(FirmID1) + "&UserID=" + Convert.ToInt32(UserID1) + "&ProductID="+ Convert.ToInt32(ProductID1) + "";
                // GetReportResponse1 rptDetails = generalUtility.InvokeGetHttpClientWithoutRequest<GetReportResponse1>(Uri, null);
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
