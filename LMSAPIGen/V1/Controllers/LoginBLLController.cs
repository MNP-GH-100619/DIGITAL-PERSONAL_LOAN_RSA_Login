
using LMSAPIGen.V1.Models.Properties;
using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;
namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Route("api/v1/MafilLogin")]
    [ApiController]
    public class LoginBLLController : Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        // GET api/login
        [HttpPost]
        public ActionResult<EmployeeLoginResponse> Post([FromBody] EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/MafilLogin";
                //EmployeeLoginResponse response = generalUtility.InvokePostHttpClient<EmployeeLoginResponse, EmployeeLoginRequest>(userLogin, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        // DELETE api/login/5
        [HttpPost("DeleteLogin")]
        public ActionResult<LogoutResponse> Delete([FromBody]EncryptedRequest Request)
        {
            LogoutResponse logoutResponse = new LogoutResponse();
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/MafilLogin/DeleteLogin";
                //LogoutResponse response = generalUtility.InvokePostHttpClient<LogoutResponse, LogoutRequest>(logoutRequest, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }

        }
        // GET: api/Employee
        [HttpPost("GetEmployee")]
        public ActionResult<EmployeeResponse> Get([FromBody] EmployeeRequest Request)
        {
            if (ModelState.IsValid)
            {
                string empid = generalUtility.DecryptPassword(Request.employeeID);
                string branch_id=generalUtility.DecryptPassword(Request.branchID);

                EmployeeRequest1 mreq= new EmployeeRequest1();
                mreq.employeeID=int.Parse(empid);
                mreq.branchID=int.Parse(branch_id);
                string Uri = appConfiguration.BaseUrlGen + "v1/MafilLogin/GetEmployee";
                 EmployeeResponse response = generalUtility.InvokePostHttpClient<EmployeeResponse, EmployeeRequest1>(mreq, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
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