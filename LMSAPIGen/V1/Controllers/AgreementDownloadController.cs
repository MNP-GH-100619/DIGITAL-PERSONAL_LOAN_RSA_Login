using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/AgreementDownload")]
    [ApiController]
    public class AgreementDownloadController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        EncryptedResponse nwresponse = new EncryptedResponse();

        [HttpGet("GetLoansForAgreementDownload")]
        public ActionResult<GetLoansForAgreementDownloadResponse> GetLoansForAgreementDownload([FromQuery] GetLoansForAgreementDownloadRequest request)
        {

            if (ModelState.IsValid)
            {
                string FromDate1 = generalUtility.DecryptPassword(request. FromDate);
                string ToDate1 = generalUtility.DecryptPassword(request. ToDate);

                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementDownload/GetLoansForAgreementDownload?FromDate=" + FromDate1 + "&ToDate="+ ToDate1 +"";
                //GetLoansForAgreementDownloadResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetLoansForAgreementDownloadResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string loanid1 = generalUtility.DecryptPassword(agreementDataRequest. loanid);

                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementDownload/GetDetailsForAgreementDownload?loanid=" + loanid1 + "";
                // AgreementResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AgreementResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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

                string loanid1 = generalUtility.DecryptPassword(agreementDataRequest.loanid);

                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementDownload/GetDigitalSign?loanid=" + loanid1 + "";
                //AgreementResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<AgreementResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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

                string loanid1 = generalUtility.DecryptPassword(agreementDtlRequest. Loanid);

                string Uri = appConfiguration.BaseUrlGen + "v1/AgreementDownload/GetAgreementDetails?loanid=" + loanid1 + "";
                // GetAgreementDetailsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetAgreementDetailsResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
