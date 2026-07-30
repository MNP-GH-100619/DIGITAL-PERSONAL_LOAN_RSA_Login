using LMSAPI.V1.TokenManager;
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
    [Route("api/v1/[controller]")]
    [ApiController]
    public class GenerateTokenController : Controller
    {

        NewPlLoginManager manager = new NewPlLoginManager();

          [HttpGet("GetToken")]
        public ActionResult<GenerateTokenResponse> Get(int branchID, string employeeID)
        {
            if (ModelState.IsValid)
            {
                GenerateTokenResponse response = new GenerateTokenResponse();
                response= manager.gettoken( branchID, employeeID);
                return (Ok(response));
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
    }
}
