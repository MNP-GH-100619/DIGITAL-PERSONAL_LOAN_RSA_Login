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
    [Route("api/v1/NewPlLogin")]
    [ApiController]
    public class NewPlLoginController : Controller
    {
        NewPlLoginManager Manager = new NewPlLoginManager();
        [HttpGet("GetEmployeeDetails")]
        public ActionResult<NewPlLoginResponse> Get([FromQuery]string empcode)
        {
            if (ModelState.IsValid)
            {
                NewPlLoginResponse Response = Manager.GetEmployeeDetails(empcode);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        [HttpGet("GetLoginData")]
        public ActionResult<GetLoginDataResponse> Getdata([FromQuery]GetloginDataRequest request)
        {
            if (ModelState.IsValid)
            {
                GetLoginDataResponse Response = Manager.getdata(request);
                return Ok(Response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}