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
    [Route("api/v1/UpiCallBack")]
    public class UpiCallBackController : Controller
    {

        UpiCallBackManager manager = new UpiCallBackManager();

        [HttpPost]
        public ActionResult<UpiResponse> Post([FromBody] UpiRequest request)
        {

            if (ModelState.IsValid)
            {
                UpiResponse resp = manager.UpiCallBack(request);
                return Ok(resp);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }

    }
}
