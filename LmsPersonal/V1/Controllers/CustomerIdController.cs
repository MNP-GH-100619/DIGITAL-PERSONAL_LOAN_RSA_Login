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
    [Route("api/v1/[Controller]")]
    public class CustomerIdController : Controller
    {
        [HttpPost("GetCustomerId")]
        public ActionResult<Customer_Phone_Response> GetPhoneno([FromBody]Customer_Phone_Request Request)
        {
            if (ModelState.IsValid)
            {
                Customer_PhoneManager customer = new Customer_PhoneManager();
                return Ok(customer.GetPhoneno(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
