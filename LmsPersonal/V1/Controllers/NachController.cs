using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using LmsPersonal.V1.BLL;



namespace LmsPersonal.V1.Controllers
{

    [Route("api/v1/[controller]")]
    [ApiController]
    public class NachController : Controller
    {
        //-----------------------------getDtl------------------------------------------------------
        [HttpPost("GetDtl")]
        public ActionResult<InstallmentResponse> GetAction([FromBody] InstallmentRequest installmentRequest)
        {
            NachManager _nachManager = new NachManager();
            if (ModelState.IsValid)
            {
                InstallmentResponse dataResponse = _nachManager.GetInstallmentDtl(installmentRequest);
                return Ok(dataResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //---------------------------------------create ach debit------------------------------------------

        [HttpPost("CreateACHDebit")]
        public ActionResult<ACHDebitResponse> CreateACHDebit([FromBody] CreateACHDebitRequest request)
        {
            if (ModelState.IsValid)
            {
                return new NachManager().createACHDebit(request);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //-----------------------------------------------get payment mode---------------------------------------

        [HttpGet("getPaymentModes")]
        public ActionResult<PaymentModeResponses> Get(int flag, [FromQuery] GeneralRequests generalRequest)
        {
            if (ModelState.IsValid)
            {
                NachManager paymentModeManager = new NachManager();
                return Ok(paymentModeManager.GetPaymentModes(flag, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //---------------------------------AddInstCollection---------------------------------------------
        [HttpPost]
        public ActionResult<CollectionResponse> Add([FromBody] CollectionRequest collectionRequest)
        {
            if (ModelState.IsValid)
            {
                NachManager achManager = new NachManager();
                return Ok(achManager.AddInstCollection(collectionRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //***********************************check bounce****************************************
        [HttpGet("getLoanData")]
        public ActionResult<InstCollectionResponses> Get([FromQuery] LoanSearchRequests loanSearchRequest, GeneralRequests generalRequest)
        {
            if (ModelState.IsValid)
            {
                NachManager instCollectionManager = new NachManager();
                return Ok(instCollectionManager.GetLoanData(loanSearchRequest, generalRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //-----------------------------------------instrument realisation--------------------------------------------
        [HttpPost("Post")]
        public ActionResult<InstrumentRealisationResponses> Post([FromBody] InstrumentRealisationRequests instrumentRealisationRequest)
        {
            if (ModelState.IsValid)
            {
                NachManager instrumentRealisationManager = new NachManager();
                return Ok(instrumentRealisationManager.AddInstrumentRealisation(instrumentRealisationRequest));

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
                NachManager _nachManager = new NachManager();
                return Ok(_nachManager.NACHResend(nachresendRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetMandateId")]
        public ActionResult<GetMandateIDResponse> GetMandateId([FromBody] GetMandateIDRequest Request)
        {
            NachManager _nachManager = new NachManager();
            if (ModelState.IsValid)
            {
                GetMandateIDResponse dataResponse = _nachManager.GetMandateId(Request);
                return Ok(dataResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }

}
