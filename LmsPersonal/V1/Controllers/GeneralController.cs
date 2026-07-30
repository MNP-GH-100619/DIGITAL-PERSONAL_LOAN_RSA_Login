using LMSAPI.V1.Models.Response;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/GeneralController")]
    [ApiController]
    public class GeneralController : Controller
    {
        
        [HttpGet]
        public ActionResult<CommonMasterReponse> Get([FromQuery]CommonMasterRequests _commonMasterRequests)
        {
            if (ModelState.IsValid)
            {
                GenManager generalManager = new GenManager();
                return Ok(generalManager.GetCommonMasterData(_commonMasterRequests));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
