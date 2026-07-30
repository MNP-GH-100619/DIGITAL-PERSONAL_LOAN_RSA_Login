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
    [Route("api/v1/SCHEMA")]
    public class SchemaController : Controller
    {
        SchemaManager Manager = new SchemaManager();
        [HttpPost("AddSchema")]
        public ActionResult<SchemaResponse> Adddata([FromBody] SchemaRequest Request)
        {
           
            if (ModelState.IsValid)
            {
                SchemaResponse Response = Manager.AddSchemadtls(Request);
                return Ok(Response);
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
                GetSchemaResponse Response = Manager.GetSchemadtls();
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetSchemaDetalisByRequestedID")]
        public ActionResult<GetSchemaResponse> Getdtls(GetSchemadtlsbyRequestidRequest request)
        {
            if (ModelState.IsValid)
            {
                GetSchemaResponse Response = Manager.Getdtls( request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}
