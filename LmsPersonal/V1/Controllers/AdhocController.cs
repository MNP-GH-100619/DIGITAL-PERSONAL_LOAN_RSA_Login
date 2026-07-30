using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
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
    [Route("api/v1/Adhoc")]
    public class AdhocController : Controller
    {
        AdhocManager adhocManager = new AdhocManager();
        [HttpPost("ChargeDtls")]
        public ActionResult<AdhocChargeResponse> Get([FromBody]AdhocChargeRequest chargeRequest)
        {
            if (ModelState.IsValid)
            {

                return Ok(adhocManager.GetChargeDetails(chargeRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<AdhocResponse> Post([FromBody]AdhocRequest adhocRequest)
        {
            if (ModelState.IsValid)
            {
                AdhocResponse adhocResponse = adhocManager.AddAdhocDetails(adhocRequest);
                return Ok(adhocResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getData")]
        public ActionResult<CommonMasterReponse> Get([FromBody]defaultparam request)
        {
            if (ModelState.IsValid)
            {
                CommonMasterReponse commonResponse = adhocManager.GetSearchData();
                return Ok(commonResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
