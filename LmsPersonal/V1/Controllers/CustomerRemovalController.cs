using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LmsPersonal.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CustomerRemovalController : ControllerBase
    {
        [HttpPost("CustomerRemoval")]
        public ActionResult<CustomerRemovalResponce> CustomerRemoval([FromBody]CustomerRemovalRequest Request)
        {
            if (ModelState.IsValid)
            {
                CustomerRemoval customermgr = new CustomerRemoval();
                return Ok(customermgr.CustomerRemovalfunction(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}