using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LMSAPI.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Models.Request;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/Customer")]
    public class CustomerController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("AddCustomerKycDtls")]
        public ActionResult<CustomerResponse> AddCustomerKycDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Customer/AddCustomerKycDtls";
                //CustomerResponse response = generalUtility.InvokePostHttpClient<CustomerResponse, CustomerRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCustomerKycDtlsForVerification")]
        public ActionResult<GetCustomerKycDtlsForVerificationResponse> Get([FromQuery]GetCustomerKycDtlsForVerificationRequest Request)
        {
            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string From_dt1 = generalUtility.DecryptPassword(Request. From_dt);
                string To_dt1 = generalUtility.DecryptPassword(Request. To_dt);

                string Uri = appConfiguration.BaseUrlGen + "v1/Customer/GetCustomerKycDtlsForVerification?From_dt=" + From_dt1 + "&To_dt=" + To_dt1 + "";
                //GetCustomerKycDtlsForVerificationResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetCustomerKycDtlsForVerificationResponse>(Uri, null);
                EncryptedResponse nwresponsee = generalUtility.EncryptedDtl(Uri);
                return Ok(nwresponsee);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetCustomerPhotoDtlsForVerification")]
        public ActionResult<GetPhotoDtlsForVerificationResponse> GetPhotoDtlsForVerification([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/Customer/GetCustomerPhotoDtlsForVerification";
                // GetPhotoDtlsForVerificationResponse response = generalUtility.InvokePostHttpClient<GetPhotoDtlsForVerificationResponse, GetPhotoDtlsForVerificationRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddcustomerAddressDtls")]
        public ActionResult<AddcustomerAddressDtlsResponse> AddcustomerAddressDtls([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;

                string Uri = appConfiguration.BaseUrlGen + "v1/Customer/AddcustomerAddressDtls";
                // AddcustomerAddressDtlsResponse response = generalUtility.InvokePostHttpClient<AddcustomerAddressDtlsResponse, AddcustomerAddressDtlsRequest>(Request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetKycDtls")]
        public ActionResult<GetKycDtlsResponse> GetKycDtls([FromQuery]GetPhotoDtlsForVerificationRequest Request)
        {

            EncryptedResponse nwresponse = new EncryptedResponse();
            if (ModelState.IsValid)
            {
                string Customerid1 = generalUtility.DecryptPassword(Request. Customerid);

                string Uri = appConfiguration.BaseUrlGen + "v1/Customer/GetKycDtls?Customerid=" + Customerid1 + "";
                // GetKycDtlsResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<GetKycDtlsResponse>(Uri, null);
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
