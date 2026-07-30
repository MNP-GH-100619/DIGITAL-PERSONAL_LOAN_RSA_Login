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
    [Route("api/v1/AgreementDownload")]
    public class AgreementDownloadController : Controller
    {
        AgreementDownloadManager manager = new AgreementDownloadManager();
        [HttpGet("GetLoansForAgreementDownload")]
        public ActionResult<GetLoansForAgreementDownloadResponse> GetLoansForAgreementDownload([FromQuery] GetLoansForAgreementDownloadRequest request)
        {

            if (ModelState.IsValid)
            {
                GetLoansForAgreementDownloadResponse Response = manager.GetLoansForAgreementDownload(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDetailsForAgreementDownload")]
        public ActionResult<AgreementResponse> GetDetailsForAgreementDownload([FromQuery]GetDetailsForAgreementDownloadRequest agreementDataRequest)
        {
            if (ModelState.IsValid)
            {
                AgreementResponse Response = manager.GetDetailsForAgreementDownload(agreementDataRequest);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetDigitalSign")]
        public ActionResult<AgreementResponse> GetDigitalSign([FromQuery]GetDetailsForAgreementDownloadRequest agreementDataRequest)
        {
            if (ModelState.IsValid)
            {
                AgreementResponse Response = manager.GetDigitalSign(agreementDataRequest);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetAgreementDetails")]
        public ActionResult<GetAgreementDetailsResponse> GetAgreementDtl([FromQuery] GetAgreementDetailsRequest agreementDtlRequest)
        {
            if (ModelState.IsValid)
            {
                GetAgreementDetailsResponse Response = manager.GetAgreementDtl(agreementDtlRequest);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
