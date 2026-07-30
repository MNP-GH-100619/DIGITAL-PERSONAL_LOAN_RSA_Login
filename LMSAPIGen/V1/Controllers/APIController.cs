using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Response;

namespace LMSAPIGen.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/APIS")]
    public class APIController:Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpGet]
        public ActionResult<APIResponse> Get([FromQuery]FirmRequest firmRequest,int apiID,APIRequest aPIRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/APIS?FIRM_ID=" + firmRequest.FIRM_ID +"&WHERE_DATA=" + aPIRequest.WHERE_DATA + "&DATA=" + aPIRequest.DATA +"&apiID="+apiID+"";
                APIResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<APIResponse>(Uri, null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost]
        public ActionResult<APIResponse> Post([FromBody]APIRequest aPIRequest,int apiID)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/APIS?apiID="+apiID+"";
                APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIRequest>(aPIRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("UpdateAPIS")]
        public ActionResult<APIResponse> Put([FromBody]APIRequest aPIRequest, int apiID)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/APIS/UpdateAPIS?apiID="+apiID+"";
                APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIRequest>(aPIRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DeleteAPIS")]
        public ActionResult<APIResponse> Patch([FromBody]APIRequest aPIRequest, int apiID)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/APIS/DeleteAPIS?apiID="+apiID+"";
                APIResponse response = generalUtility.InvokePostHttpClient<APIResponse, APIRequest>(aPIRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
