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
using LmsPersonal.V1.Models.Response;
using static LMSAPI.V1.Models.Request.CustomerRequest;

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Customer")]
    public class CustomerController : Controller
    {        
        [HttpPost("AddCustomerKycDtls")]
        public ActionResult<CustomerResponse> AddCustomerKycDtls([FromBody]CustomerRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerManager customermgr = new CustomerManager();
                return Ok(customermgr.AddCustomerKycDtls(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetCustomerKycDtlsForVerification")]
        public ActionResult<GetCustomerKycDtlsForVerificationResponse> Get([FromQuery]GetCustomerKycDtlsForVerificationRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerManager customermgr = new CustomerManager();
                return Ok(customermgr.GetCustomerKycDtlsForVerification(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("GetCustomerPhotoDtlsForVerification")]
        public ActionResult<GetPhotoDtlsForVerificationResponse> GetPhotoDtlsForVerification([FromBody]GetPhotoDtlsForVerificationRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerManager customermgr = new CustomerManager();
                return Ok(customermgr.GetPhotoDtlsForVerification(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AddcustomerAddressDtls")]
        public ActionResult<AddcustomerAddressDtlsResponse> AddcustomerAddressDtls([FromBody]AddcustomerAddressDtlsRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerManager customermgr = new CustomerManager();
                return Ok(customermgr.AddcustomerAddressDtls(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetKycDtls")]
        public ActionResult<GetKycDtlsResponse> GetKycDtls([FromQuery]GetPhotoDtlsForVerificationRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerManager customermgr = new CustomerManager();
                return Ok(customermgr.GetKycDtls(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
