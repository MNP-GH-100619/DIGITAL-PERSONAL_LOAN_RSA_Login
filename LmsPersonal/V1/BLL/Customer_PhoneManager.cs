using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class Customer_PhoneManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public Customer_Phone_Response GetPhoneno(Customer_Phone_Request Request)
        {
            Customer_Phone_Response Response = new Customer_Phone_Response();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                //string query = "select * from table(fn_pl_installment_schedule(" + _installmentScheduleRequest.LOAN_AMT + "," + _installmentScheduleRequest.TENURE + "," + _installmentScheduleRequest.ROI + ",'" + _installmentScheduleRequest.TENURE_DTLS + "'," + _installmentScheduleRequest.SCHEME_ID + "))";
                string query = "select t.customer_id from mana0809.pl_loan_master t where (t.loan_id='" + Request.loan_id + "' or t.customer_id='" + Request.loan_id + "')";
                string cust_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                string custData = objDbConnectionHandler.GetRecord<string>("select  mana0809.Fn_Cust_DataFill('" + cust_id + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                string query1 = "select t.cust_id from mana0809.customer t where t.phone2='" + Request.loan_id + "'";
                string cust_id1 = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);

                if (cust_id != null || cust_id1 != null)
                {
                    if (cust_id != null)
                    {
                        Response.Cust_id = cust_id;
                    }
                    else
                    {
                        Response.Cust_id = cust_id1;
                    }

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }


    }
}
