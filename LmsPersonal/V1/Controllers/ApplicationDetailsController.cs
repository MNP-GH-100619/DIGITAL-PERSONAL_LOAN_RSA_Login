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
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ApplicationDetailsController : ControllerBase
    {


        [HttpPost]
        public ActionResult<ApplicationidResponse> Post([FromBody]ApplicationidRequest request)
        {
            if (ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.GetDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("customerDetails")]
        public ActionResult<DtlResponse> customerDetails([FromBody]CustomerDtlRequest request)
        {
            if (ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.CustomerDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("NomineeDetails")]
        public ActionResult<DtlResponse> NomineeDetails([FromBody]NomineeRequest request)
        {
            if (ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.NomineeDtl(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("QuestionDetails")]
        public ActionResult<DtlResponse> QuestionDetails([FromBody]QuestionRequest request)
        {
            if (ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.QuestionDetails(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("FetchingTenure")]
        public ActionResult<FetchTenureResponce>FetchTenure([FromBody]FetchTenureRequest _FetchTenureRequest)
        {
            if(ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.FetchTenure(_FetchTenureRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        
        [HttpPost("FetchInterestrate")]
        public ActionResult<FetchInterestRateResponce>FetchInterestRate([FromBody]FetchInterestRateResquest _FetchInterestRateResquest)
        {
            if (ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.FetchInterestRate(_FetchInterestRateResquest));

            }
            else
            {
                return BadRequest(ModelState);  
            }
        }

        [HttpPost("CustMobileNO")]
        public ActionResult<CustMobileResponse> addvefdata([FromBody]CustMobileRequest Resquest)
        {
            if (ModelState.IsValid)
            {
                GetApplicationIdManager applicationidManager = new GetApplicationIdManager();
                return Ok(applicationidManager.getmobdata(Resquest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}