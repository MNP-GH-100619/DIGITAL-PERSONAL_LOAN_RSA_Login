using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static LMSAPIGen.V1.Models.Request.DuedateChangeExternalRequest;
using static LMSAPIGen.V1.Models.Response.DuedatechangeExtrenalResponse;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/DuedatechangeExternal")]
    public class DuedatechangeExternalController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        private string authHeader;
        [HttpPost("Templates")]
        public ActionResult<TemplatesResponse> post([FromBody]TemplatesRequest req,string filename)
        {
            if (ModelState.IsValid)
            {
                TemplatesResponse response = new TemplatesResponse();
                string Uri = appConfiguration.getdigigourl + "v2/client/template/"+filename+"/create_sign_request";
                var tuple = generalUtility.InvokePostHttpClientdigigo<TemplatesResponse,TemplatesRequest>(req, Uri, authHeader);
                response = tuple.Item1;
                return response;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetTemplatesFormat")]
        public ActionResult<GetTemplatesResponse> GetUpdatedKycDetails(string documentId)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {

                GetTemplatesResponse resp = new GetTemplatesResponse();
                string Uri = appConfiguration.getdigigourl + "v2/client/document/"+documentId+"?name_validation=true";
                // resp = generalUtility.InvokeGetHttpClientWithoutRequestdigigo<GetTemplatesResponse>(Uri, null);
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
