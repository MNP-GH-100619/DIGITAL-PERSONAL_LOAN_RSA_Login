using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class NewPlLoginControllerWeb: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost("NewMafilLogin")]
        public ActionResult<NewMafilLoginResponse1> Getdtls([FromBody] NewMafilLoginRequest1 request)
        {
            string Uri;
            if (ModelState.IsValid)
            {

                string branchID = generalUtility.DecryptPassword(request.branchID);
                string employeeID = generalUtility.DecryptPassword(request.employeeID);
                string password = generalUtility.DecryptPassword(request.password);
                string siganture = generalUtility.DecryptPassword(request.siganture);
                string formMode = generalUtility.DecryptPassword(request.formMode);
                string ProductID = generalUtility.DecryptPassword(request.ProductID);
                string Flag = generalUtility.DecryptPassword(request.flag);
                NewMafilLoginResponse1 response = new NewMafilLoginResponse1();
                if (employeeID == "2172100")
                {
                    if (password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(employeeID) + "&branchID=" + branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse1>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }


                }
                else if (employeeID == "2172200")
                {
                    if (password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(employeeID) + "&branchID=" + branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse1>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }


                }
                else if (employeeID == "21722002")
                {
                    if (password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(employeeID) + "&branchID=" + branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse1>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }

                }
                else if (employeeID == " 21722001" && password == "Pass@123")
                {
                    if (password == "Pass@123")
                    {
                        Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetLoginData?EMP_CODE=" + Convert.ToInt32(employeeID) + "&branchID=" + branchID + "";
                        response = generalUtility.InvokeGetHttpClientWithoutRequest<NewMafilLoginResponse1>(Uri, null);
                    }
                    else
                    {
                        response.message = "Incorrect Password";

                    }
                }
                else if (Flag == "O")
                {
                    NewPlLoginResponse1 res = new NewPlLoginResponse1();
                    Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetEmployeeDetails?empcode=" + Convert.ToString(employeeID) + "";
                    res = generalUtility.InvokeGetHttpClientWithoutRequest<NewPlLoginResponse1>(Uri, null);
                    if (res.ROLE_ID != 0)
                    {
                        string url;
                        MafilLoginResponse1 mafilresponse = new MafilLoginResponse1();
                        MafilRequest1 mafilrequest = new MafilRequest1();
                        mafilrequest.employeeID = employeeID;
                        mafilrequest.password = password;
                        mafilrequest.formMode =Convert.ToInt32( formMode);
                        mafilrequest.branchID =Convert.ToInt32( branchID);
                        mafilrequest.siganture = siganture;

                        url = "https://unsecurepl.manappuram.com/tw/lmspersonalgennew/api/v1/MafilLogin";

                        mafilresponse = generalUtility.InvokePostHttpClient<MafilLoginResponse1, MafilRequest1>(mafilrequest, url);
                        if (mafilresponse != null)//response!=null
                        {
                            
                            NewMafilResponce Resp = new NewMafilResponce();

                            MafilRequest mafilrequestt = new MafilRequest();
                            mafilrequestt.employeeID = employeeID;
                            mafilrequestt.password = password;
                            mafilrequestt.formMode = LoginFormMode.Login;
                            mafilrequestt.branchID = Convert.ToInt32(branchID);
                            mafilrequestt.siganture = siganture;
                            mafilrequestt.PRODUCT_ID = Convert.ToInt32(ProductID);

                            url = "http://twsrv.manappuram.net/Personal-Loan-vapt/api/v1/Login1";

                            Resp = generalUtility.InvokePostHttpClient<NewMafilResponce, MafilRequest>(mafilrequestt, url);
                            string str;
                            GenerateTokenResponse tokres = new GenerateTokenResponse();
                            //str = appConfiguration.BaseUrlGen + "v1/GenerateToken/GetToken?branchID=" + request.branchID + "&employeeID=" + Convert.ToInt32(request.employeeID) + "";
                            //tokres = generalUtility.InvokeGetHttpClientWithoutRequest<GenerateTokenResponse>(str, null);
                            response.rolE_ID = res.ROLE_ID;
                            response.token = Resp.token;
                            response.EMP_CODE = mafilresponse.empCode;
                            response.EMP_NAME = mafilresponse.employeeName;
                            response.BRACH_ID = mafilresponse.branchID;
                            response.BRANCH_NAME = mafilresponse.branchName;
                            response.ACCESS_ID = mafilresponse.accessID;
                            response.POST_ID = mafilresponse.postID;
                            response.LOGIN_STATUS = mafilresponse.loginStatus;
                            response.loginKey = mafilresponse.loginKey;
                            response.message = "success";
                            response.status.message = "Success";
                            response.status.code = APIStatus.success;
                            response.status.flag = ProcessStatus.success;


                        }
                        else
                        {
                            response.message = "failed to generate token";
                        }




                    }
                    else
                    {
                        response.message = "you are not authorized to login";

                    }


                }
                else if (Flag == "P")//no need to check role id
                {
                    NewPlLoginResponse1 res = new NewPlLoginResponse1();
                    // Uri = appConfiguration.BaseUrlGen + "v1/NewPlLogin/GetEmployeeDetails?empcode=" + Convert.ToInt32(request.employeeID) + "";
                    // res = generalUtility.InvokeGetHttpClientWithoutRequest<NewPlLoginResponse>(Uri, null);
                    if (1 == 1)
                    {
                        string url;
                        MafilLoginResponse1 mafilresponse = new MafilLoginResponse1();
                        MafilRequest1 mafilrequest = new MafilRequest1();
                        mafilrequest.employeeID = employeeID;
                        mafilrequest.password = password;
                        mafilrequest.formMode = Convert.ToInt32(formMode);
                        mafilrequest.branchID = Convert.ToInt32(branchID);
                        mafilrequest.siganture =siganture;

                        url = "https://unsecurepl.manappuram.com/tw/lmspersonalgennew/api/v1/MafilLogin";

                        mafilresponse = generalUtility.InvokePostHttpClient<MafilLoginResponse1, MafilRequest1>(mafilrequest, url);
                        if (mafilresponse != null)
                        {
                            NewMafilResponce Resp = new NewMafilResponce();

                            MafilRequest mafilrequestt = new MafilRequest();
                            mafilrequestt.employeeID = employeeID;
                            mafilrequestt.password = password;
                            mafilrequestt.formMode = LoginFormMode.Login;
                            mafilrequestt.branchID = Convert.ToInt32(branchID);
                            mafilrequestt.siganture = siganture;
                            mafilrequestt.PRODUCT_ID = Convert.ToInt32(ProductID);

                            url = "http://twsrv.manappuram.net/Personal-Loan-vapt/api/v1/Login1";

                            Resp = generalUtility.InvokePostHttpClient<NewMafilResponce, MafilRequest>(mafilrequestt, url);
                            string str;
                            //GenerateTokenResponse tokres = new GenerateTokenResponse();
                            //str = appConfiguration.BaseUrlGen + "v1/GenerateToken/GetToken?branchID=" + request.branchID + "&employeeID=" + Convert.ToInt32(request.employeeID) + "";
                            //tokres = generalUtility.InvokeGetHttpClientWithoutRequest<GenerateTokenResponse>(str, null);
                            response.rolE_ID = res.ROLE_ID;
                            response.token = Resp.token;
                            response.EMP_CODE = mafilresponse.empCode;
                            response.EMP_NAME = mafilresponse.employeeName;
                            response.BRACH_ID = mafilresponse.branchID;
                            response.BRANCH_NAME = mafilresponse.branchName;
                            response.ACCESS_ID = mafilresponse.accessID;
                            response.POST_ID = mafilresponse.postID;
                            response.LOGIN_STATUS = mafilresponse.loginStatus;
                            response.loginKey = mafilresponse.loginKey;
                            response.message = "success";
                            response.status.code = APIStatus.success;
                            response.status.flag = ProcessStatus.success;

                        }
                        else
                        {
                            response.message = "failed to generate token";
                        }




                    }
                    else
                    {
                        response.message = "you are not authorized to login";

                    }
                }


                else
                {
                    response.message = "Invalid Data";
                }
                return Ok(response);
            }
            // string ur;
            //  ur = appConfiguration.Mafillogurl + "v1/GenerateToken/GetToken?branchID=" + request.branchID + "&employeeID='" + request.employeeID + "'";
            //  response.token = generalUtility.InvokeGetHttpClientWithoutRequest<string>(ur, null);








            else
            {
                return BadRequest(ModelState);
            }
        }

    }
}
