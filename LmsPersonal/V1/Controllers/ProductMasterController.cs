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
    [Route("api/v1/Products")]
    public class ProductMasterController : Controller
    {
        [HttpGet]
        public ActionResult<ProductMasterResponse> Get(int flag, [FromQuery]FirmRequest1 firmRequest)
        {
            if (ModelState.IsValid)
            {
                ProductMasterManager productMasterManager = new ProductMasterManager();
                return Ok(productMasterManager.GetProducts(flag, firmRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
