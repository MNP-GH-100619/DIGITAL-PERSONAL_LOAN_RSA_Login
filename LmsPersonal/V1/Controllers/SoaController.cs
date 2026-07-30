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
    [Route("api/v1/Soa")]
    public class SoaController : Controller
    {
        [HttpGet("GetSoaDetails")]
        public ActionResult<SoaResponse> GetSoaDetails([FromQuery]SoaRequest Request)
        {
            if (ModelState.IsValid)
            {
                SoaManager soaManager = new SoaManager();
                return Ok(soaManager.GetSoaDetails(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetBounceCharge")]
        public ActionResult<BounceChargeResponse> GetBounceCharge([FromQuery]BounceChargeRequest Request)
        {
            if (ModelState.IsValid)
            {
                SoaManager soaManager = new SoaManager();
                return Ok(soaManager.GetBounceCharge(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetChargeDetails")]
        public ActionResult<GetChargeDtlResponse> GetChargeDetails([FromBody]GetChargeDtlRequest _getChargeDtlRequest)
        {
            if (ModelState.IsValid)
            {
                SoaManager soaManager = new SoaManager();
                return Ok(soaManager.GetChargeDetails(_getChargeDtlRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
