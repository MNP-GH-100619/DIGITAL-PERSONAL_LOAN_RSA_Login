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
    [Route("api/v1/Insurance1")]
    public class Insurance1Controller : Controller
    {
        Insurance1Manager insurance1Manager = new Insurance1Manager();
        [HttpPost("InsuranceDetails")]
        public ActionResult<Insurance1Response> InsuranceDetails([FromBody]Insurance1Request _insurance1Request)
        {
            if (ModelState.IsValid)
            {
                return Ok(insurance1Manager.InsuranceDetails(_insurance1Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpGet("GetInsuranceDetails")]
        public ActionResult<GetInsuranceResponse> GetInsuranceDetails()
        {
            if (ModelState.IsValid)
            {
                
                return Ok(insurance1Manager.GetInsuranceDetails());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }

}
