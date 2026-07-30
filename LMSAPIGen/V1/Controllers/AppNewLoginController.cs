using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;


namespace LMSAPIGen.V1.Controllers
{
    
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AppNewLoginController1 : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        RsaHelper rasaHelper = new RsaHelper();
        AppConfiguration appConfiguration = new AppConfiguration();

        private readonly ILogger<AppNewLoginController1> _logger;

        

        [HttpPost("NewAppLogin")]
        public ActionResult<EncryptedResponse> GetUserid([FromBody] AppNewLoginRequest loginRequest)
        {
            //EncryptedResponse nwresponse = new EncryptedResponse();
            var path = Path.Combine(Directory.GetCurrentDirectory(), "log.txt");
            var path1 = Path.Combine(Directory.GetCurrentDirectory(), "log1.txt");

            //var logText = "CustID"+ loginRequest.custId+"password"+loginRequest.password+"Deviceid"+loginRequest.devId+"Langid"+loginRequest.langId;

            //System.IO.File.AppendAllText(path, logText + Environment.NewLine);


            if (ModelState.IsValid)
            {
                AppNewLoginRequest newrequest = new AppNewLoginRequest();


             

                string cust_id= rasaHelper.Decrypt(loginRequest.cust_Id);
                string password = rasaHelper.Decrypt(loginRequest.password);

                string dev_id = rasaHelper.Decrypt(loginRequest.dev_Id);
                string lang_id = rasaHelper.Decrypt(loginRequest.lang_Id);

                newrequest.cust_Id = cust_id;

                newrequest.password = password;
                newrequest.dev_Id = dev_id;
                newrequest.lang_Id = lang_id;

                var logText = "CustID"+ cust_id + "password"+ password + "Deviceid"+ dev_id + "Langid"+ lang_id;

                System.IO.File.AppendAllText(path, logText + Environment.NewLine);

                string Uri = appConfiguration.BaseUrlGen + "v1/AppNewLogin/NewAppLogin";
                AppNewLoginResponse response = generalUtility.InvokePostHttpClient<AppNewLoginResponse, AppNewLoginRequest>(newrequest, Uri);
                //string response = "";
                string json = JsonConvert.SerializeObject(response);
                var logText1 = json;

                System.IO.File.AppendAllText(path1, response + Environment.NewLine);


                int len = Encoding.UTF8.GetByteCount(json);
                string encrypted = rasaHelper.Encrypt(json);



               // string decrypteddata = rasaHelper.Decrypt(json);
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
