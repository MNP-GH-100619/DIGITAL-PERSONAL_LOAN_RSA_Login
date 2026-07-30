using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.BLL;

namespace LmsPersonal.V1.Controllers
{
    //[Produces("application/json")]
    [Route("api/v1/GstCalculations")]
    [ApiController]
    public class GstDetails: Controller
    {
        [HttpPost]
        public ActionResult<GSTDetailsResponse> Post([FromBody]GSTCalculationRequest Request)
        {
            if (ModelState.IsValid)
            {
                GSTcalculationDetails gstdetails = new  GSTcalculationDetails();
                return Ok(gstdetails.GstCalculation(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
