using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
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
    public class SchemaController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("AddSchema")]
        public ActionResult<SchemaResponse> Adddata([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SCHEMA/AddSchema";
                // SchemaResponse response = generalUtility.InvokePostHttpClient<SchemaResponse, SchemaRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetSchemaDetalis")]
        public ActionResult<GetSchemaResponse> Get()
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/SCHEMA/GetSchemaDetalis";
                GetSchemaResponse response = generalUtility.InvokePostHttpClientWithoutRequest < GetSchemaResponse>( Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetSchemaDetalisByRequestedID")]
        public ActionResult<GetSchemaResponse> Getdtls(EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/SCHEMA/GetSchemaDetalisByRequestedID";
                //GetSchemaResponse response = generalUtility.InvokePostHttpClient<GetSchemaResponse, GetSchemadtlsbyRequestidRequest>(request,Uri);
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
