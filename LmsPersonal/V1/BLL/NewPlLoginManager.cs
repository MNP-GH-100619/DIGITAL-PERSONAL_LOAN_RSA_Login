using DataAccessLibrary;
using LMSAPI.V1.TokenManager;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class NewPlLoginManager
    {
        DbConnectionHandler objDbConnectionHandler  = new DbConnectionHandler();
        public NewPlLoginResponse GetEmployeeDetails( string empcode)
        {

            NewPlLoginResponse response = new NewPlLoginResponse();
            
            try
            {

                string query = "select ROLE_ID from lms_los.pl_employee_login t where t.emp_code='" + empcode + "'";
                response.ROLE_ID = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (response.ROLE_ID!=0)
                {


                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = "failed";
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }
        public GenerateTokenResponse gettoken(int branchID, string employeeID)
        {
            GenerateTokenResponse response = new GenerateTokenResponse();
            JwtTokenManager manager = new JwtTokenManager();
            
            response.Token = manager.CreateToken(branchID, employeeID);
            if(response.Token!=null)
            {
                string query;
                query = "insert into  lms_los.pl_login_token_handler (EMP_CODE,LOGIN_BRANCH_ID,TOKEN,DURATION,STATUS,STARTTIME,Endtime,TOKENUPDATETIME) values(" + employeeID+","+branchID+",'" + response.Token + "',30,1,sysdate,sysdate + (.000694 * 30),sysdate + (.000694 * (30-2)))";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                if(result>0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.Message = "Success";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.Message = "Failed";
                    response.status.flag = ProcessStatus.failed;

                }


            }
            else
            {
                response.Message = "Failed to Generate Token";
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                
                response.status.flag = ProcessStatus.failed;


            }


            return response;

        }
        public GetLoginDataResponse getdata(GetloginDataRequest request)
        {
            GetLoginDataResponse response = new GetLoginDataResponse();
           
           response= objDbConnectionHandler.GetRecord<GetLoginDataResponse>("select * from lms_los.LOGIN_DATA t where t.EMP_CODE='"+request.EMP_CODE+"'", DbConnectionHandler.SQLMode.Query, null);
            if(response!=null)
            {
                GenerateTokenResponse Response = new GenerateTokenResponse();
                NewPlLoginManager manager = new NewPlLoginManager();
                int emp_code;
                int brachid;
                emp_code = request.EMP_CODE;
                brachid = request.branchID;

                Response = manager.gettoken(brachid,Convert.ToString(emp_code));
                if (Response != null)
                {
                    response.token = Response.Token;
                    response.message = Response.Message;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;




                }
                else
                {
                    response.message = "Failed To Generate Token";

                    response.status.code = APIStatus.failed;
                    response.status.message = "failed";
                    response.status.flag = ProcessStatus.failed;

                }

            }
            else
            {

                response.status.code = APIStatus.failed;
                response.status.message = "failed";
                response.status.flag = ProcessStatus.failed;

            }
            return response;

        }
    }
}
