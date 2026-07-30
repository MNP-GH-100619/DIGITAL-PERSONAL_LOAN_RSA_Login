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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class LoginController1 : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpGet("GetUseridLoginDetails1")]
        public ActionResult<LoginuserdetailsResponse1> GetUseridLoginDetails1([FromQuery]LoginUserDetailsRequest1 loginRequest)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string employeeID1 = generalUtility.DecryptPassword(loginRequest. employeeID);
                string firmID1 = generalUtility.DecryptPassword(loginRequest. firmID);
                string flag1 = generalUtility.DecryptPassword(loginRequest. flag);
                string productID1 = generalUtility.DecryptPassword(loginRequest. productID);

                string Uri = appConfiguration.BaseUrlGen + "v1/Login1/GetUseridLoginDetails1?employeeID=" +employeeID1 + "&firmID=" + Convert.ToInt32(firmID1) + "&productID=" + Convert.ToInt32(productID1) + "&flag=" + Convert.ToInt32(flag1) + "";
                // LoginuserdetailsResponse1 response = generalUtility.InvokeGetHttpClientWithoutRequest<LoginuserdetailsResponse1>(Uri, null);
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
