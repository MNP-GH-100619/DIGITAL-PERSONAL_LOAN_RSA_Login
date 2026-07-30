using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Response;
using LMSAPI.V1.TokenManager;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Data;
using System.Collections.Generic;
using static GlobalValues.GlobalVariables;
using static GlobalValues.GlobalVariables.Constants;
//using APIBaseClassLibrary.V1.BLL;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using LMSAPI.V1.Models.Properties;
using System.Linq;

namespace LMSAPI.V1.BLL
{
    public class LoginBLL 
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        protected byte[] getEdata(string userName, string password)
        {
            MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
            byte[] hashedDataBytes;
            UTF8Encoding encoder = new UTF8Encoding();
            hashedDataBytes = md5Hasher.ComputeHash(encoder.GetBytes(userName + "raju" + password));
            return hashedDataBytes;
        }
        public EmployeeLoginResponse userLogin(EmployeeLoginRequest request)
        {
            DBAccessHelper helper = new DBAccessHelper();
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
            //hashedDataBytes1 = getEdata(request.employeeID.ToString(), request.password);

            //OracleParameter[] parm_coll1 = new OracleParameter[1];
            //parm_coll1[0] = new OracleParameter("psd", OracleDbType.Raw);
            //parm_coll1[0].Value = hashedDataBytes1;
            //parm_coll1[0].Direction = ParameterDirection.Input;
            //int val = helper.ExecuteNonQuery(sql, parm_coll1);

            EmployeeLoginResponse response = new EmployeeLoginResponse();
            try
            {
                int login = -1;
                switch (request.formMode)
                {
                    case LoginFormMode.Login:
                        {
                            JwtTokenManager jwtToken = new JwtTokenManager();
                            string token = string.Empty;




                            token = jwtToken.CreateToken(request.branchID, request.employeeID.ToString());
                            if (!String.IsNullOrEmpty(token))
                            {
                                
                                                                                  
                                
                                    OracleParameter[] parm_coll = new OracleParameter[21];
                                    try
                                    {

                                        byte[] hashedDataBytes;
                                        hashedDataBytes = getEdata(request.employeeID.ToString(), request.password);

                                        parm_coll[0] = new OracleParameter("var_employeeid", OracleDbType.Decimal);
                                        parm_coll[0].Value = request.employeeID;
                                        parm_coll[0].Direction = ParameterDirection.Input;
                                        parm_coll[1] = new OracleParameter("var_passwd", OracleDbType.Raw, 1000);
                                        parm_coll[1].Value = hashedDataBytes;
                                        parm_coll[1].Direction = ParameterDirection.Input;

                                        parm_coll[2] = new OracleParameter("var_branchid", OracleDbType.Decimal);
                                        parm_coll[2].Value = request.branchID;
                                        parm_coll[2].Direction = ParameterDirection.Input;

                                        parm_coll[3] = new OracleParameter("var_token", OracleDbType.Varchar2, 1000);
                                        parm_coll[3].Value = token;
                                        parm_coll[3].Direction = ParameterDirection.Input;

                                        parm_coll[4] = new OracleParameter("var_token_duration", OracleDbType.Decimal);
                                        parm_coll[4].Value = (int)Durations.Token;
                                        parm_coll[4].Direction = ParameterDirection.Input;

                                        parm_coll[5] = new OracleParameter("var_otp_duration", OracleDbType.Decimal);
                                        parm_coll[5].Value = (int)Durations.LoginOTP;
                                        parm_coll[5].Direction = ParameterDirection.Input;

                                        parm_coll[6] = new OracleParameter("var_signature_data", OracleDbType.Varchar2, 500);
                                        parm_coll[6].Value = request.siganture;
                                        parm_coll[6].Direction = ParameterDirection.Input;

                                        parm_coll[7] = new OracleParameter("var_accessid", OracleDbType.Decimal);
                                        parm_coll[7].Direction = ParameterDirection.Output;
                                        parm_coll[8] = new OracleParameter("var_roleid", OracleDbType.Decimal);
                                        parm_coll[8].Direction = ParameterDirection.Output;
                                        parm_coll[9] = new OracleParameter("var_emp_br", OracleDbType.Decimal);
                                        parm_coll[9].Direction = ParameterDirection.Output;
                                        parm_coll[10] = new OracleParameter("var_passwd_flg", OracleDbType.Decimal);
                                        parm_coll[10].Direction = ParameterDirection.Output;

                                        parm_coll[11] = new OracleParameter("firmID", OracleDbType.Decimal);
                                        parm_coll[11].Direction = ParameterDirection.Output;
                                        parm_coll[12] = new OracleParameter("firmName", OracleDbType.Varchar2, 200);
                                        parm_coll[12].Direction = ParameterDirection.Output;
                                        parm_coll[13] = new OracleParameter("employeeName", OracleDbType.Varchar2, 100);
                                        parm_coll[13].Direction = ParameterDirection.Output;
                                        parm_coll[14] = new OracleParameter("branchName", OracleDbType.Varchar2, 100);
                                        parm_coll[14].Direction = ParameterDirection.Output;
                                        parm_coll[15] = new OracleParameter("postID", OracleDbType.Decimal);
                                        parm_coll[15].Direction = ParameterDirection.Output;

                                        parm_coll[16] = new OracleParameter("OTP", OracleDbType.Decimal);
                                        parm_coll[16].Direction = ParameterDirection.Output;
                                        parm_coll[17] = new OracleParameter("OTPmoblie_no", OracleDbType.Varchar2, 100);
                                        parm_coll[17].Direction = ParameterDirection.Output;
                                        parm_coll[18] = new OracleParameter("LoginKey", OracleDbType.Varchar2, 500);
                                        parm_coll[18].Direction = ParameterDirection.Output;
                                        parm_coll[19] = new OracleParameter("error_msg", OracleDbType.Varchar2, 1000);
                                        parm_coll[19].Direction = ParameterDirection.Output;
                                        parm_coll[20] = new OracleParameter("error_status", OracleDbType.Decimal, 100);
                                        parm_coll[20].Direction = ParameterDirection.Output;

                                        helper.ExecuteNonQuery("proc_ValidateEmployee", parm_coll);
                                    if ((Convert.ToInt64(parm_coll[20].Value.ToString()) == Constants.LoginFlags.Flag_Success))
                                    {
                                        if ((Convert.ToInt64(parm_coll[10].Value.ToString()) >= 1) && (Convert.ToInt64(parm_coll[10].Value.ToString()) < 7) && (request.branchID == (Convert.ToInt64(parm_coll[9].Value.ToString()))))
                                        {
                                            response.loginStatus = LoginStatus.validUser;
                                            response.firmID = Convert.ToInt32(parm_coll[11].Value.ToString());
                                            response.firmName = parm_coll[12].Value.ToString();
                                            response.empCode = request.employeeID;
                                            response.employeeName = parm_coll[13].Value.ToString();
                                            response.branchID = Convert.ToInt32(parm_coll[9].Value.ToString());
                                            response.branchName = parm_coll[14].Value.ToString();
                                            response.accessID = Convert.ToInt32(parm_coll[7].Value.ToString());
                                            response.roleID = Convert.ToInt32(parm_coll[8].Value.ToString());

                                            int checkToken = 0;
                                            DataTable dt = new DataTable();
                                            string checkTokenQuery = "select count(*)  from LOGIN_TOKEN_HANDLER t  where t.emp_code =  " + request.employeeID + " and t.login_branch_id =  " + request.branchID + " and t.status = 1 and endtime <= sysdate";
                                            dt = helper.ExecuteDataSet(checkTokenQuery).Tables[0];
                                            checkToken = Convert.ToInt32(dt.Rows[0][0]);
                                            if (checkToken == 1)
                                            {
                                                response.token = token;
                                            }
                                            else
                                            {
                                                string TokenQuery = "select t.token  from LOGIN_TOKEN_HANDLER t  where t.emp_code = " + request.employeeID + " and t.login_branch_id =  " + request.branchID + "  and t.status = 1";
                                                dt = helper.ExecuteDataSet(TokenQuery).Tables[0];
                                                response.token = dt.Rows[0][0].ToString();
                                            }

                                            response.status.code = APIStatus.success;
                                            response.status.message = "Success";
                                            response.status.flag = ProcessStatus.success;
                                        }
                                        else
                                        {
                                            response.status.code = APIStatus.failed;
                                            response.status.message = "Failed";
                                            response.loginStatus = LoginStatus.inValidUser;
                                            response.status.flag = ProcessStatus.success;
                                        }
                                    }
                                    else if ((Convert.ToInt64(parm_coll[20].Value.ToString()) == Constants.LoginFlags.Flag_Failed))
                                    {
                                        response.status.code = APIStatus.failed;
                                        response.status.message = parm_coll[19].Value.ToString();
                                        response.loginStatus = LoginStatus.inValidUser;
                                        response.status.flag = ProcessStatus.success;
                                    }
                                    else if ((Convert.ToInt64(parm_coll[20].Value.ToString()) == Constants.LoginFlags.Flag_NoMobileNumber))
                                    {
                                        response.status.code = APIStatus.NoMobileNumber;
                                        response.status.message = parm_coll[19].Value.ToString();
                                        response.loginStatus = LoginStatus.inValidUser;
                                        response.status.flag = ProcessStatus.success;
                                    }
                                    else if ((Convert.ToInt64(parm_coll[20].Value.ToString()) == Constants.LoginFlags.Flag_OTP_Sent))
                                    {
                                        response.token = token;
                                        response.status.code = APIStatus.OTP_SentTOClient;
                                        response.mobileNumber = parm_coll[17].Value.ToString();
                                        response.loginKey = parm_coll[18].Value.ToString();
                                        response.status.message = parm_coll[19].Value.ToString();
                                        response.loginStatus = LoginStatus.inValidUser;
                                        response.status.flag = ProcessStatus.success;
                                    }
                                    else if ((Convert.ToInt64(parm_coll[20].Value.ToString()) == Constants.LoginFlags.Flag_OTP_Already_Sent))
                                    {
                                        response.token = token;
                                        response.status.code = APIStatus.OTP_AlreadySent;
                                        response.mobileNumber = parm_coll[17].Value.ToString();
                                        response.loginKey = parm_coll[18].Value.ToString();
                                        response.status.message = parm_coll[19].Value.ToString();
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
        /// <Created></Created>
        /// <summary>User Logout</summary> 
        public LogoutResponse userLogout(LogoutRequest logoutRequest)
        {
            LogoutResponse logoutResponse = new LogoutResponse();
            try
            {
                DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update LOGIN_TOKEN_HANDLER set status = " + TokenStatus.manualExpired + " where emp_code = " + logoutRequest.employeeCode + " and token = '" + logoutRequest.token + "' and status = " + TokenStatus.open + "");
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
        public EmployeeResponse getEmployeeDetails(EmployeeRequest request)
        {
            EmployeeResponse response = new EmployeeResponse();
            try
            {
                //DBAccessHelper helper = new DBAccessHelper();
                objDbConnectionHandler = new DbConnectionHandler();
                string query = "";
                query = "select a.firm_id firmID,b.firm_name firmName,a.emp_code empCode,a.emp_name employeeName,c.branch_id branchID,";
                query += " c.branch_name branchName,a.post_id,a.access_id accessID,a.designation_id roleID,a.post_id postID from employee_master a";
                query += " inner join firm_master b on a.firm_id=b.firm_id ";
                query += " inner join branch_master c on a.branch_id=c.branch_id and a.firm_id=c.firm_id where 1=1 ";

                if (request.employeeID > 0)
                {
                    query += "and a.status_id in (1,10) and a.emp_code = " + request.employeeID;
                }
                if (request.branchID > 0)
                {
                    query += " and  a.branch_id = " + request.branchID;
                }


                List<EmployeeProperties> employee = objDbConnectionHandler.GetRecords<EmployeeProperties>(query, DbConnectionHandler.SQLMode.Query, null);              
                if (employee != null && employee.Count > 0)
                {
                    response.employeeList = employee;
                    response.count = employee.Count;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No data found for your search";
                    response.status.flag = ProcessStatus.success;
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
    }
}
