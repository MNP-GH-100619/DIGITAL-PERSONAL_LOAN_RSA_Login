using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NewPlLoginController : Controller
    {
        EncryptedResponse response1 = new EncryptedResponse();
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("NewMafilLogin")]
        public ActionResult<NewMafilLoginResponse> Getdtls([FromBody] NewMafilLoginRequest request)
        {
            string Uri;
            if (ModelState.IsValid)
            {

                string branchID = generalUtility.DecryptPassword(request. branchID);
                string employeeID = generalUtility.DecryptPassword(request.employeeID);
                string password = generalUtility.DecryptPassword(request.password);
                string siganture = generalUtility.DecryptPassword(request. siganture);
                string formMode = generalUtility.DecryptPassword(request. formMode);
                string ProductID = generalUtility.DecryptPassword(request.ProductID);
                string device_id = generalUtility.DecryptPassword(request. device_id);
                string Flag = generalUtility.DecryptPassword(request. Flag);
                string langId = generalUtility.DecryptPassword(request. langId);





                NewMafilLoginResponse response = new NewMafilLoginResponse();
                if (request.employeeID == "2172100")
                {
                    if (request.password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(request.employeeID) + "&branchID=" + request.branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }


                }
                else if (request.employeeID == "2172200")
                {
                    if (request.password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(request.employeeID) + "&branchID=" + request.branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }


                }
                else if (request.employeeID == "21722002")
                {
                    if (request.password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(request.employeeID) + "&branchID=" + request.branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }

                }
                else if (request.employeeID == " 21722001" && request.password == "Pass@123")
                {
                    if (request.password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(request.employeeID) + "&branchID=" + request.branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }
                }

                else if (Flag == "1")
                {
                    string Url;
                    MafilRequestNew mafilrequestt = new MafilRequestNew();
                    NewMafilResponce Resp = new NewMafilResponce();

                    mafilrequestt.uid = employeeID;
                    mafilrequestt.pass = password;
                    mafilrequestt.device_id = device_id;
                    mafilrequestt.langId = langId;

                    Url = "https://unsecurepl.manappuram.com/pl_loginapi/api/v1/Login/GetLogin?uid=" + mafilrequestt.uid + "&pass=" + mafilrequestt.pass + "&device_id=" + mafilrequestt.device_id + "&langId=" + mafilrequestt.langId + "";
                    Resp = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilResponce>(Url, null);

                    response.customerid = Resp.customerid;
                    response.customername = Resp.customername;
                   // response.custlang = Resp.custlang;
                    //response.uniquesessid = Resp.uniquesessid;
                    //response.requestid = Resp.requestid;
                   // response.status1 = Resp.status;
                    //response.result = Resp.result;
                    //response.mpinstatus = Resp.mpinstatus;


                    string url;
                    NewmafResponce Respp = new NewmafResponce();

                    MafilRequest mafilrequest = new MafilRequest();
                    mafilrequest.employeeID = employeeID;
                    mafilrequest.password = password;
                    mafilrequest.formMode = LoginFormMode.Login;
                    mafilrequest.branchID =Convert.ToInt32(branchID);
                    mafilrequest.siganture = siganture;
                    mafilrequest.PRODUCT_ID =Convert.ToInt32(ProductID);

                    url = "http://twsrv.manappuram.net/Personal-Loan-vapt/api/v1/Login1";

                    Respp = generalUtility.InvokePostHttpClient<NewmafResponce, MafilRequest>(mafilrequest, url);

                    //response.status = Respp.status;
                    response.token = Respp.token;
                    // response.customerid = Resp. empCode;
                    // response.customername = Resp. employeeName;
                    // response.custlang = Resp.custlang;
                    // response.uniquesessid = Resp.uniquesessid;
                    // response.requestid = Resp.requestid;
                    //// response.status1 = Resp.status;
                    // response.result = Resp.result;
                    // response.mpinstatus = Resp.mpinstatus;
                    //response.status.code = APIStatus.success;
                    //response.status.flag = ProcessStatus.success;

                    response.message = "success";
                    response.status.message = "Success";
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;


                    string contents = JsonConvert.SerializeObject(response);
                    string stri = generalUtility.EncryptPassword(contents);


                    response1.message = stri;



                }

            }
            return Ok(response1);
        }

    }
}


