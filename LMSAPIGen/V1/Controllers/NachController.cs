using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NachController : Controller
    {
            GeneralUtility generalUtility = new GeneralUtility();
            AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("GetDtl")]
        public ActionResult<InstallmentResponse> GetAction([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/GetDtl";
                // InstallmentResponse response = generalUtility.InvokePostHttpClient<InstallmentResponse, InstallmentRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("CreateACHDebit")]
        public ActionResult<ACHDebitResponse> CreateACHDebit([FromBody] CreateACHDebitRequest request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/CreateACHDebit";
                ACHDebitResponse response = generalUtility.InvokePostHttpClient<ACHDebitResponse, CreateACHDebitRequest>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getPaymentModes")]
        public ActionResult<PaymentModeResponses> Get([FromBody] GeneralRequests request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/getPaymentModes";
                PaymentModeResponses response = generalUtility.InvokePostHttpClient<PaymentModeResponses, GeneralRequests>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<CollectionResponse> Add([FromBody] CollectionRequest request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/Add";
                CollectionResponse response = generalUtility.InvokePostHttpClient<CollectionResponse, CollectionRequest>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("getLoanData")]
        public ActionResult<InstCollectionResponses> Get([FromQuery] LoanSearchRequests loanSearchRequest, [FromQuery] GeneralRequests generalRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/getLoanData?SEARCH_TYPE=" + loanSearchRequest.SEARCH_TYPE + "&SEARCH_DATA=" + loanSearchRequest.SEARCH_DATA + "&FIRM_ID=" + generalRequest.FIRM_ID + "&PRODUCT_ID=" + generalRequest.PRODUCT_ID + "";
                InstCollectionResponse response = generalUtility.InvokeGetHttpClientWithoutRequest<InstCollectionResponse>(Uri, null);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("Post")]
        public ActionResult<InstrumentRealisationResponses> Post([FromBody] InstrumentRealisationRequests request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/Post";
                InstrumentRealisationResponses response = generalUtility.InvokePostHttpClient<InstrumentRealisationResponses, InstrumentRealisationRequests>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("NACHResend")]
        public ActionResult<NACHResendResponse> NACHResend([FromBody] NachresendRequest nachresendRequest)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/NACHResend";
                NACHResendResponse response = generalUtility.InvokePostHttpClient<NACHResendResponse, NachresendRequest>(nachresendRequest, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetMandateId")]
        public ActionResult<GetMandateIDResponse> GetMandateId([FromBody] GetMandateIDRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.BaseUrlGen + "v1/Nach/GetMandateId";
                GetMandateIDResponse response = generalUtility.InvokePostHttpClient<GetMandateIDResponse, GetMandateIDRequest>(Request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}