using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace LmsPersonal.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MobileAgreementController:Controller
    {
        [HttpPost("MobileAgreementdtls")]
        public ActionResult<MobileAgreementResponse> Post([FromBody]MobileAgreementRequest request)
        {
            if (ModelState.IsValid)
            {
                MobileAgreementManager Manager = new MobileAgreementManager();
                return Ok(Manager.GetMobileAgreement(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
