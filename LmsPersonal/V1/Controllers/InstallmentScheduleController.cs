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
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Response;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/InstallmentSchedule")]
    public class InstallmentScheduleController : Controller
    {
        [HttpPost("getInstallmentSchedule")]
        public ActionResult<InstallmentScheduleResponse> Get([FromBody]InstallmentScheduleRequest installmentScheduleRequest)
        {
            if (ModelState.IsValid)
            {
                InstallmentScheduleManager installmentScheduleManager = new InstallmentScheduleManager();
                return Ok(installmentScheduleManager.GetInstallmentSchedule(installmentScheduleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("getInstallmentScheduleForAgreement")]
        public ActionResult<InstallmentScheduleResponse> getInstallmentScheduleForAgreement([FromQuery]InstallmentScheduleRequest installmentScheduleRequest)
        {
            if (ModelState.IsValid)
            {
                InstallmentScheduleManager installmentScheduleManager = new InstallmentScheduleManager();
                return Ok(installmentScheduleManager.getInstallmentScheduleForAgreement(installmentScheduleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("getDetailsForAgreement")]
        public ActionResult<getDetailsForAgreementResponse> getDetailsForAgreement([FromQuery]getDetailsForAgreementRequest Request)
        {
            if (ModelState.IsValid)
            {
                InstallmentScheduleManager installmentScheduleManager = new InstallmentScheduleManager();
                return Ok(installmentScheduleManager.getDetailsForAgreement(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }        
        [HttpGet("getInstallmentScheduleNew")]
        public ActionResult<InstallmentScheduleResponse> getInstallmentScheduleNew([FromQuery]InstallmentScheduleRequest installmentScheduleRequest)
        {
            if (ModelState.IsValid)
            {
                InstallmentScheduleManager installmentScheduleManager = new InstallmentScheduleManager();
                return Ok(installmentScheduleManager.GetInstallmentScheduleNew(installmentScheduleRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("getDetailsForAgreementExistLoans")]
        public ActionResult<getDetailsForAgreementResponse> getDetailsForAgreementExistLoans([FromQuery]getDetailsForAgreementRequest Request)
        {
            if (ModelState.IsValid)
            {
                InstallmentScheduleManager installmentScheduleManager = new InstallmentScheduleManager();
                return Ok(installmentScheduleManager.getDetailsForAgreementExistLoans(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
