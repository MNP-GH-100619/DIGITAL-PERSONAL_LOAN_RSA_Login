using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AppDenyConsentController:ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();

        [HttpPost("AllowDeny")]
        public ActionResult<DenyConstentResponse> AgreementSearch([FromBody]DenyConstentRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/AppDenyConsent/allowdeny";
                DenyConstentResponse response = generalUtility.InvokePostHttpClient<DenyConstentResponse, DenyConstentRequest>(Request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("Getdata")]
        public ActionResult<GetDenyConstentResponse> AgreementSearch([FromQuery]GetDenyConstentRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/AppDenyConsent/Getdata?cust_id="+ Request.cust_id +"";
                GetDenyConstentResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetDenyConstentResponse>(Uri,null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
