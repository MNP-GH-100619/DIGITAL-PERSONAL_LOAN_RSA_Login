using LMSAPI.V1.BLL;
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
    [Route("api/v1/KARZAAPI")]
    public class ExternalController : Controller
    {
        [HttpPost("KycConfirm")]
        public ActionResult<ExternalResponse0> Get([FromBody]ExternalRequest0 request)
        {
            if (ModelState.IsValid)
            {
                ExternalManager ExternalManager = new ExternalManager();
                return Ok(ExternalManager.KycDtls(request));
            }
            else
            {
                return BadRequest(ModelState);
            }


        }
        [HttpGet("GetKycDetails")]
        public ActionResult<ExternalKycResponse> GetKycDetails(KycDetailsrequest req)
        {
            if (ModelState.IsValid)
            {
                ExternalManager ExternalManager = new ExternalManager();
                return Ok(ExternalManager.GetKycDetailsRequest(req));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetKycImageDetails")]
        public ActionResult<ExternalKycImageResponse> GetKycImageDetails(kycimagerequest req)
        {
            if (ModelState.IsValid)
            {
                ExternalManager ExternalManager = new ExternalManager();
                return Ok(ExternalManager.GetKycImageDetailsRequest(req));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetUpdatedKycDetails")]
        public ActionResult<ExternalKycReportResponse> GetUpdatedKycDetails(UpdatedKycDetailsrequest req)
        {
            if (ModelState.IsValid)
            {
                ExternalManager ExternalManager = new ExternalManager();
                return Ok(ExternalManager.GetUpdatedKycDetails(req));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        //[HttpGet("GetUpdatedKycDetailsforrejects")]
        //public ActionResult<ExternalKycReportResponsereject> GetUpdatedKycDetailsforreject(UpdatedKycDetailsrequestforreject req)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ExternalManager ExternalManager = new ExternalManager();
        //        return Ok(ExternalManager.GetUpdatedKycDetailsforreject(req));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        //[HttpGet("GetKycImageDetailsForRejects")]
        //public ActionResult<ExternalKycImageResponse> GetKycImageDetailsForrejects(kycimagerequest req)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        ExternalManager ExternalManager = new ExternalManager();
        //        return Ok(ExternalManager.GetKycImageDetailsRequest(req));
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
    }
}
