using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using Microsoft.Extensions.Configuration;
using GlobalLibrary;
using LMSAPIGen.V1.Utilities;
namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class InstallmentScheduleController : Controller
    {
        EncryptedResponse nwresponse = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("getInstallmentSchedule")]
        public ActionResult<InstallmentScheduleResponse> Get([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentSchedule/getInstallmentSchedule";
                // InstallmentScheduleResponse response = generalUtility.InvokePostHttpClient<InstallmentScheduleResponse, InstallmentScheduleRequest>(installmentScheduleRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getInstallmentScheduleForAgreement")]
        public ActionResult<InstallmentScheduleResponse> getInstallmentScheduleForAgreement([FromQuery]InstallmentScheduleRequest Request)
        {
            if (ModelState.IsValid)
            {
                string LOAN_AMT1 = generalUtility.DecryptPassword(Request. LOAN_AMT);
                string ROI1 = generalUtility.DecryptPassword(Request.ROI);
                string SCHEME_ID1 = generalUtility.DecryptPassword(Request. SCHEME_ID);
                string TENURE1 = generalUtility.DecryptPassword(Request. TENURE);
                string TENURE_DTLS1 = generalUtility.DecryptPassword(Request. TENURE_DTLS);



                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentSchedule/getInstallmentScheduleForAgreement?ROI="+ Convert.ToDecimal(ROI1) + "&LOAN_AMT="+Convert.ToDecimal( LOAN_AMT1) + "&SCHEME_ID=" + Convert.ToDecimal(SCHEME_ID1) + "&TENURE_DTLS=" + TENURE_DTLS1 + "&TENURE=" + Convert.ToInt32(TENURE1) + "";
                // InstallmentScheduleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentScheduleResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string LOAN_AMT1 = generalUtility.DecryptPassword(Request.LOAN_AMT);
                string ROI1 = generalUtility.DecryptPassword(Request.ROI);
                string TENURE1 = generalUtility.DecryptPassword(Request. TENURE);
                string customerid1 = generalUtility.DecryptPassword(Request.customerid);

                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentSchedule/getDetailsForAgreement?LOAN_AMT=" + Convert.ToDecimal(LOAN_AMT1) + "&TENURE=" + Convert.ToInt32(TENURE1) + "&ROI=" + Convert.ToDecimal(ROI1) + "&customerid=" + customerid1 + "";
                // getDetailsForAgreementResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getDetailsForAgreementResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string LOAN_AMT1 = generalUtility.DecryptPassword(installmentScheduleRequest.LOAN_AMT);
                string ROI1 = generalUtility.DecryptPassword(installmentScheduleRequest.ROI);
                string SCHEME_ID1 = generalUtility.DecryptPassword(installmentScheduleRequest.SCHEME_ID);
                string TENURE1 = generalUtility.DecryptPassword(installmentScheduleRequest.TENURE);
                string TENURE_DTLS1 = generalUtility.DecryptPassword(installmentScheduleRequest.TENURE_DTLS);

                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentSchedule/getInstallmentScheduleNew?ROI=" + Convert.ToDecimal(ROI1) + "&LOAN_AMT=" + Convert.ToDecimal(LOAN_AMT1) + "&SCHEME_ID=" + Convert.ToInt32(SCHEME_ID1) + "&TENURE_DTLS=" + TENURE_DTLS1 + "&TENURE="+ Convert.ToInt32(TENURE1) + "";
                // InstallmentScheduleResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstallmentScheduleResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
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
                string LOAN_AMT1 = generalUtility.DecryptPassword(Request.LOAN_AMT);
                string ROI1 = generalUtility.DecryptPassword(Request.ROI);
                string TENURE1 = generalUtility.DecryptPassword(Request.TENURE);
                string customerid1 = generalUtility.DecryptPassword(Request.customerid);

                string Uri = appConfiguration.BaseUrlGen + "v1/InstallmentSchedule/getDetailsForAgreementExistLoans?LOAN_AMT=" + Convert.ToDecimal(LOAN_AMT1) + "&TENURE=" + Convert.ToInt32(TENURE1) + "&ROI=" + Convert.ToDecimal(ROI1) + "&customerid=" + Request.customerid + "";
                // getDetailsForAgreementResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<getDetailsForAgreementResponse>(Uri, null);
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
