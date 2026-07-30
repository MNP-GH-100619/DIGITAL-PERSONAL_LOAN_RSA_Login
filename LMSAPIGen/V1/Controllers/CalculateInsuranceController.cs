using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using Microsoft.Extensions.Configuration;
using GlobalLibrary;
using LMSAPIGen.V1.Utilities;


namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CalculateInsuranceController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<InsurancePostResponse> Post([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/Insurance";
                // InsurancePostResponse response = generalUtility.InvokePostHttpClient<InsurancePostResponse, InsuranceRequest>(insuranceRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getLoanDetails")]
        public ActionResult<InsuranceResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/Insurance/getCalculateInsurance";
                // InsuranceResponse response = generalUtility.InvokePostHttpClient<InsuranceResponse, CalculateInsuranceRequest>(calculateInsuranceRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetScheme")]
        public ActionResult<GetSchemeResponse> GetScheme([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/Insurance/GetScheme";
                // GetSchemeResponse response = generalUtility.InvokePostHttpClient<GetSchemeResponse, GetSchemeRequest>(getSchemeRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
