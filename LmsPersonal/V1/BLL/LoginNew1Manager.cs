using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.TokenManager;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;
using static GlobalValues.GlobalVariables.Constants;

namespace LmsPersonal.V1.BLL
{
    public class LoginNew1Manager
    {
       
        public NewLoginResponse GetLoginDetails(NewLoginRequest request)
        {
            //DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
            PasswordSecurity _passwordSecurity = new PasswordSecurity();
            NewLoginResponse response = new NewLoginResponse();
           



            try
            {

                string passcode = _passwordSecurity.Decrypt(request.password);
                //string qry = "select t.password from mana0809.employee_master t where t.emp_code="+request.empcode+"";
                //string pass= dbConnectionHandler.GetRecord<string>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (passcode != null)
                {
                    response.PASSWORD = passcode;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {

                }
               
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.internalexception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;

            }
            return response;
        }
        public LoginResponse1 userLogin(LoginRequest1 request)
        {
            /*
             
             1. Validate user with the given user credentials and Log the validate process (Failed or Succes)
                If the user (username only) is failed to login for 5 times, then lock that particular user 
             2. Is the user is valid then check whether the Second factor is enabled or not
             3. If the User is not validated then return negative msg to the client
             4. If second factor is enabled then Generate the OTP and save to the DB, include OTP duration and expiration after min period (ex: Max 5 mint)
             5. Else generate the token and update the login key in the Log table and send to the client
             6. 
             
             */

            //----------------------------------
            //string sql = "update  employee_master set  password=:psd   where emp_code=" + request.employeeID + "";
            //byte[] hashedDataBytes1;
            //hashedDataBytes1 = employee.getEdata(request.employeeID.ToString(), request.password);

            //OracleParameter[] parm_coll1 = new OracleParameter[1];
            //parm_coll1[0] = new OracleParameter("psd", OracleDbType.Raw);
            //parm_coll1[0].Value = hashedDataBytes1;
            //parm_coll1[0].Direction = ParameterDirection.Input;
            //int val = helper.ExecuteNonQuery(sql, parm_coll1);
            //-----------------------------------

            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            LoginResponse1 response = new LoginResponse1();
            
            PasswordSecurity objPassword = new PasswordSecurity();
            EmployeeLoginRequest1 request1 = new EmployeeLoginRequest1();

            string passwrd = string.Empty;
           // passwrd = objPassword.Encrypt(request.password);
           // passwrd = request.password;
            try
            {
                int login = -1;
                switch (request.formMode)
                {
                    case LoginFormMode.Login:
                        {

                            //int branchID = objDbConnectionHandler.GetRecord<Int32>("select branch_id from user_master where emp_code = '" + request.employeeID + "' and password = '" + request.password + "' and status_id = 1", DbConnectionHandler.SQLMode.Query, null);
                            //if (branchID != 0)
                            //{
                            //request.branchID = branchID;
                            JwtTokenManager jwtToken = new JwtTokenManager();
                            string token = string.Empty;
                            token = jwtToken.CreateToken(request.branchID, request.employeeID);
                            if (!String.IsNullOrEmpty(token))
                            {
                                string strings;
                                objDbConnectionHandler = new DbConnectionHandler();
                                DynamicParameters param1 = new DynamicParameters();
                                try
                                {
                                    param1.Add("var_employeeid", request.employeeID, DbType.String, ParameterDirection.Input, 500);
                                    param1.Add("var_passwd", request.password, DbType.String, ParameterDirection.Input, 500);
                                    param1.Add("var_branchid", request.branchID, DbType.Int32, ParameterDirection.Input, 500);
                                    param1.Add("var_token", token, DbType.String, ParameterDirection.Input, 1500);
                                    param1.Add("var_token_duration", (int)Durations.Token, DbType.Int32, ParameterDirection.Input, 500);
                                    param1.Add("var_signature_data", request.siganture, DbType.String, ParameterDirection.Input, 500);
                                    param1.Add("var_productid", request.PRODUCT_ID, DbType.Int32, ParameterDirection.Input, 500);
                                    //   param1.Add("var_firmid", request.firmID, DbType.Int32, ParameterDirection.Input, 500);
                                    param1.Add("error_msg", null, DbType.String, ParameterDirection.Output, 1500);
                                    objDbConnectionHandler.ExecuteNonQuery("lms_los.LMS_proc_ValidateEmployee1", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                                    strings = param1.Get<string>("error_msg").ToString();
                                    string[] data = strings.Split('^');
                                    if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Success)
                                    {

                                        response.loginStatus = LoginStatus.validUser;
                                        response.firmID = Convert.ToInt32(data[2]);
                                        response.firmName = Convert.ToString(data[3]);
                                        response.employeeName = Convert.ToString(data[5]);
                                        response.branchName = Convert.ToString(data[6]);
                                        response.empCode = Convert.ToString(data[4]);
                                        response.productID = Convert.ToInt32(request.PRODUCT_ID);
                                        response.branchID = request.branchID;
                                        int checkToken = 0;
                                        DataTable dt = new DataTable();
                                        checkToken = objDbConnectionHandler.GetRecord<Int32>("select count(*)  from lms_los.LOGIN_TOKEN_HANDLER t  where t.emp_code =  '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + " and t.status = 1 and endtime <= sysdate and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                                        if (checkToken == 1)
                                        {
                                            response.token = token;
                                        }
                                        else
                                        {
                                            string tokens = objDbConnectionHandler.GetRecord<string>("select t.token  from lms_los.LOGIN_TOKEN_HANDLER t  where t.emp_code = '" + request.employeeID + "' and t.login_branch_id =  " + request.branchID + "  and t.status = 1 and t.product_id = " + request.PRODUCT_ID + "", DbConnectionHandler.SQLMode.Query, null);
                                            response.token = tokens;
                                        }

                                        request1.branchID = request.branchID;
                                        request1.employeeID = Convert.ToInt32(request.employeeID);
                                        request1.formMode = request.formMode;
                                        //request1.password = "Karma@1234";
                                        request1.password = request.password;
                                        request1.siganture = request.siganture;

                                        string Uri = "https://unsecurepl.manappuram.com/tw/lmspersonalgennew/api/v1/MafilLogin";
                                        EmployeeLoginResponse1 response1 = InvokePostHttpClient<EmployeeLoginResponse1, EmployeeLoginRequest1>(request1, Uri);
                                        ////


                                        response.branchName = response1.branchName;
                                        response.empCode = response1.empCode.ToString();
                                        response.employeeName = response1.employeeName;
                                        response.firmID = response1.firmID;
                                        response.firmName = response1.firmName;
                                        response.loginKey = response1.loginKey;
                                        response.loginStatus = response1.loginStatus;

                                        response.status = response1.status;











                                        string qry = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from lms_los.role_function_details t1,lms_los.function_master t2 where t1.function_id = t2.function_id and (t2.status_id = 1 or t2.status_id = 3) and t1.product_id = " + request.PRODUCT_ID + " and t2.product_id = " + request.PRODUCT_ID + " and t1.role_id in(select role_id from lms_los.user_role_Details t3,lms_los.user_master t4 where t3.user_id = t4.user_id and t4.emp_code = '" + response.empCode + "')  order by t2.parent_id";
                                        List<RoleFunctionProperties> rolefunctionList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                                        List<RoleFunctionProperties> roletmpList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                                        int parentId1 = 0;
                                        int count;
                                        List<RoleFunctionProperties> list = new List<RoleFunctionProperties>();
                                        foreach (RoleFunctionProperties roleFunctionProperties in roletmpList)
                                        {
                                            int parentId = roleFunctionProperties.PARENT_ID;
                                            if (parentId != parentId1 && parentId != 0)
                                            {
                                                qry = "select distinct t2.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from lms_los.function_master t2 where (t2.status_id = 1 or t2.status_id = 3) and t2.function_id = " + roleFunctionProperties.PARENT_ID + " and t2.product_id = " + request.PRODUCT_ID + "  order by t2.function_name";
                                                List<RoleFunctionProperties> rolefnList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                                                rolefunctionList.Add(rolefnList[0]);
                                                if (Convert.ToInt32(rolefnList[0].PARENT_ID) != 0)
                                                {
                                                    list = rolefunctionList.Where(i => i.FUNCTION_ID == Convert.ToInt32(rolefnList[0].PARENT_ID)).ToList();

                                                    if (list == null || list.Count() == 0)
                                                    {
                                                        qry = "select distinct t2.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON from lms_los.function_master t2 where (t2.status_id = 1 or t2.status_id = 3) and t2.function_id = " + rolefnList[0].PARENT_ID + " and t2.product_id = " + request.PRODUCT_ID + "  order by t2.function_name";
                                                        List<RoleFunctionProperties> rolefnMainList = objDbConnectionHandler.GetRecords<RoleFunctionProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                                                        rolefunctionList.Add(rolefnMainList[0]);
                                                        if (rolefnMainList[0].FUNCTION_ID == 5)
                                                        {
                                                            count = 1;
                                                        }

                                                    }
                                                }
                                                parentId1 = parentId;
                                            }
                                        }
                                        rolefunctionList = rolefunctionList.OrderBy(o => o.FUNCTION_ID).ToList();
                                        response.rolefunctionList = rolefunctionList;
                                        response.status.code = APIStatus.success;
                                        response.status.message = "Success";
                                        response.status.flag = ProcessStatus.success;
                                    }
                                    else if (Convert.ToInt64(data[1]) == Constants.LoginFlags.Flag_Failed)
                                    {
                                        response.status.code = APIStatus.failed;
                                        response.status.message = Convert.ToString(data[0]);
                                        response.loginStatus = LoginStatus.inValidUser;
                                        response.status.flag = ProcessStatus.success;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    response.status.flag = ProcessStatus.failed;
                                    response.status.code = APIStatus.exception;
                                    response.status.message = "Exception :- " + ex.Message;
                                }
                            }
                            else
                            {
                                response.status.flag = ProcessStatus.failed;
                                response.status.code = APIStatus.faileTOGenerateToken;
                                response.status.message = "Failed to generate token";
                            }
                            //}
                            //else
                            //{
                            //    response.status.flag = ProcessStatus.failed;
                            //    response.status.code = APIStatus.no_Data_Found;
                            //    response.status.message = "Invalid username/password";

                            //}
                            break;
                        }
                }


            }
            catch (Exception e)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = e.Message;
            }

            return response;
        }

        public LogoutResponse1 userLogout(LogoutRequest1 logoutRequest)
        {
            LogoutResponse1 logoutResponse = new LogoutResponse1();
            try
            {
                DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update lms_los.LOGIN_TOKEN_HANDLER set status = " + TokenStatus.manualExpired + " where emp_code = '" + logoutRequest.employeeID + "' and token = '" + logoutRequest.token + "' and status = " + TokenStatus.open + "");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    logoutResponse.status.code = APIStatus.success;
                    logoutResponse.status.message = "Success";
                    logoutResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    logoutResponse.status.code = APIStatus.failed;
                    logoutResponse.status.message = "Updation Failed";
                    logoutResponse.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                logoutResponse.status.flag = ProcessStatus.failed;
                logoutResponse.status.code = APIStatus.exception;
                logoutResponse.status.message = ex.Message;

            }
            return logoutResponse;
        }
        public ValidationResponse ValidateToken(ValidationRequest validationRequest)
        {
            ValidationResponse validationResponse = new ValidationResponse();
            try
            {
                int count = 0;
                DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
                 count = objDbConnectionHandler.GetRecord<Int32>("select count(*)  from lms_los.LOGIN_TOKEN_HANDLER t where t.token = '" + validationRequest.userContextObj + "' and t.status = 1 ", DbConnectionHandler.SQLMode.Query, null);

                if (count == 1)
                {
                    validationResponse.status.code = APIStatus.success;
                    validationResponse.status.message = "Success";
                    validationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    validationResponse.status.code = APIStatus.failed;
                    validationResponse.status.message = "Session Expired Please Login Again";
                    validationResponse.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                validationResponse.status.flag = ProcessStatus.failed;
                validationResponse.status.code = APIStatus.exception;
                validationResponse.status.message = ex.Message;

            }
            return validationResponse;
        }

        public T InvokePostHttpClient<T, F>(F obj, string url)
        {

            HttpResponseMessage response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
            string contents = JsonConvert.SerializeObject(obj);
            var jsonResponse = string.Empty;
            Object ob = new object();
            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Clear();
                response = httpClient.PostAsync(url, new StringContent(contents, Encoding.UTF8, "application/json")).Result;
                if (response.IsSuccessStatusCode)
                {

                    jsonResponse = response.Content.ReadAsStringAsync().Result.ToString();
                    ob = JsonConvert.DeserializeObject<T>(jsonResponse);

                }

            }

            return (T)ob;
        }
    }
}
