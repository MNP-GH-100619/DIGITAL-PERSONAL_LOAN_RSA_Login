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

namespace LMSAPI.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/Whatsapp")]
    public class WhatsappController : Controller
    {     
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody]WhatsappRequest whatsappRequest)
        {
            if (ModelState.IsValid)
            {
                WhatsappManager whatsappManager = new WhatsappManager();              
                return Ok(whatsappManager.AddWhatsappDtl(whatsappRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustDetails")]
        public ActionResult<WhatsappResponse> Get([FromBody]getCustDetailsRequest request)
        {
            if (ModelState.IsValid)
            {
                WhatsappManager whatsappManager = new WhatsappManager();
                return Ok(whatsappManager.GetCustDetails(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustData")]
        public ActionResult<WhatsappResponse> Get([FromBody]getCustDataRequest request)
        {
            if (ModelState.IsValid)
            {
                WhatsappManager whatsappManager = new WhatsappManager();
                return Ok(whatsappManager.GetCustData(request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}
