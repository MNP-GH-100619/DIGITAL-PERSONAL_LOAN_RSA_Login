using GlobalLibrary;
using LMSAPIGen.V1.BLL;
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class WhatsappController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<InstCollectionResponse> Post([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
            //    string cust_id = generalUtility.DecryptPassword(Request.custID);
            //    string flag = generalUtility.DecryptPassword(Request.flag);
             string str=Request.inputdata;
                
                var token = HttpContext.Request.Headers["Authorization"];
                string Uri = appConfiguration.BaseUrlGen + "v1/Whatsapp";
                //InstCollectionResponse response = generalUtility.InvokePostHttpClient<InstCollectionResponse, getCustDataRequest>(whatsappRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp2(str, Uri,token);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustDetails")]
        public ActionResult<WhatsappResponse> Get([FromBody] getCustDetailsRequest Request)
        {
            if (ModelState.IsValid)
            {
                string cust_id = generalUtility.DecryptPassword(Request.custID);
                //var token = HttpContext.Request.Headers["Authorization"];
                string Uri = appConfiguration.BaseUrlGen + "v1/Whatsapp/getCustDetails";
                getCustDetailsRequest mreq = new getCustDetailsRequest();
                mreq.custID = cust_id;
                WhatsappResponse response = generalUtility.InvokePostHttpClient<WhatsappResponse, getCustDetailsRequest>(mreq, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("getCustData")]
        public ActionResult<WhatsappResponse> Get1([FromBody] getCustDataRequest Request)
        {
            if (ModelState.IsValid)
            {
                string cust_id = generalUtility.DecryptPassword(Request.custID);
                string flag=generalUtility.DecryptPassword(Request.flag);
                getCustDataRequest1 mreq = new getCustDataRequest1();
                mreq.custID=cust_id;
                mreq.flag=int.Parse(flag);
                
                string Uri = appConfiguration.BaseUrlGen + "v1/Whatsapp/getCustData";
               WhatsappResponse response = generalUtility.InvokePostHttpClient<WhatsappResponse, getCustDataRequest1>(mreq, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
