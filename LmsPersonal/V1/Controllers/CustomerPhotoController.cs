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
    [Route("api/v1/CustomerPhoto")]
    public class CustomerPhotoController : Controller
    {
        CustomerPhotoManager manager = new CustomerPhotoManager();
        [HttpPost("AddCustomerPhoto")]
        public ActionResult<CustomerPhotoResponse> AddCustomerPhoto([FromBody] CustomerPhotoRequest request)
        {

            if (ModelState.IsValid)
            {
                CustomerPhotoResponse Response = manager.AddCustomerPhoto(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
