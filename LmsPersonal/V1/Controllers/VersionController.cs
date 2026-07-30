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

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Version")]
    public class VersionController : Controller
    {       
        [HttpPost]
        public ActionResult<PayuLogResponse> Post([FromBody]VersionRequest versionRequest)
        {
            if (ModelState.IsValid)
            {
                VersionManager versionManager = new VersionManager();
                return Ok(versionManager.AddVersion(versionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }      
    }
}
