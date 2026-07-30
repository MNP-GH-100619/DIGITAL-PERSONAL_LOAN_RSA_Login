using DataAccessLibrary;
using LMSAPI.V1.TokenManager;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.CodeAnalysis.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class AppNewLoginManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public AppNewLoginResponse Get(AppNewLoginRequest Request)
        {
            NewPlLoginManager manager = new NewPlLoginManager();
            objDbConnectionHandler = new DbConnectionHandler();
            GenerateTokenResponse Response = new GenerateTokenResponse();
            AppNewLoginResponse response = new AppNewLoginResponse();
            
            int branchID = 0;
            
            try
            {
                string query8 = "select t.cust_id from mana0809.customer t where (t.cust_id='" + Request.cust_Id+ "' or t.phone2='"+Request.cust_Id+"')";
                string custid = objDbConnectionHandler.GetRecord<string>(query8, DbConnectionHandler.SQLMode.Query, null);
                if (custid != "")
                {
                    string query = "select count(*) from mana0809.pl_customer t where t.customer_id='" + custid + "' and  t.maxpreapprovedamount>0";
                    int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);


                    if (count > 0)
                    {
                        string query2 = "select count(*) from lms_los.pl_customer t where t.customer_id='" + custid + "' and t.maxpreapprovedamount>0";
                        int count1 = objDbConnectionHandler.GetRecord<int>(query2, DbConnectionHandler.SQLMode.Query, null);
                        if (count1 > 0)
                        {
                            string query3 = "select count(*) from lms_los.tbl_pl_customer t where t.customer_id='" + custid + "' and t.maxpreapprovedamount>0";

                            int count2 = objDbConnectionHandler.GetRecord<int>(query3, DbConnectionHandler.SQLMode.Query, null);
                            if (count2 > 0)
                            {

                                string query4 = "select t.customer_id,t.customer_name from lms_los.pl_customer t where t.customer_id='" + custid + "'";
                                List<AppLoginProperties> instScheduleList = objDbConnectionHandler.GetRecords<AppLoginProperties>(query4, DbConnectionHandler.SQLMode.Query, null);
                                if (instScheduleList.Count > 0)
                                {

                                    string query5 = "select count(*)  from mana0809.tbl_online_user_credentials t where utl_raw.cast_to_varchar2(t.cpass)='" + Request.password + "'";
                                    int count3 = objDbConnectionHandler.GetRecord<int>(query5, DbConnectionHandler.SQLMode.Query, null);
                                    if (count3 > 0)
                                    {
                                        string query6 = "select t.loan_id  from mana0809.pl_loan_master t where t.customer_id='" + custid + "'";

                                        string loanID = objDbConnectionHandler.GetRecord<string>(query6, DbConnectionHandler.SQLMode.Query, null);
                                        Response = manager.gettoken(0, Convert.ToString(loanID));

                                        response.token = Response.Token;

                                        response.customerdetails = instScheduleList;
                                        response.status.code = APIStatus.success;
                                        response.status.message = "Success";
                                        response.status.flag = ProcessStatus.success;
                                    }
                                    else
                                    {
                                        response.status.code = APIStatus.no_Data_Found;
                                        response.status.message = "Invalid User id or Password| Please try again";
                                        response.status.flag = ProcessStatus.failed;
                                    }

                                }
                            }
                            else
                            {
                                response.status.code = APIStatus.no_Data_Found;
                                response.status.message = "Invalid User id or Password| Please try again";
                                response.status.flag = ProcessStatus.failed;

                            }


                        }
                        else
                        {
                            response.status.code = APIStatus.no_Data_Found;
                            response.status.message = "Invalid User id or Password| Please try again";
                            response.status.flag = ProcessStatus.failed;

                        }


                        //response.status.code = APIStatus.success;
                        //response.status.message = "Success";
                        //response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.message = "Invalid User id or Password| Please try again";
                        response.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Invalid User id or Password";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return response;
        }


    }
}
