using DataAccessLibrary;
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
    public class ClosedLoanManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ClosedLoanResponse ClosedLoan(ClosedLoanRequest Request)
        {
            ClosedLoanResponse Response = new ClosedLoanResponse();
            try
            {
                string query = string.Empty;
                query = "SELECT MAX(t.value_dt)as value_dt, t.loan_no FROM pl_loan_tran t JOIN mana0809.pl_loan_master l ON t.loan_no = l.loan_id WHERE l.loan_status = 0 AND t.value_dt BETWEEN to_date( '" + Request.Start_Date + "','dd-mm-yyyy') AND to_date( '" + Request.End_Date + "','dd-mm-yyyy')GROUP BY t.loan_no";
                Response.closedloan = objDbConnectionHandler.GetRecords<ClosedLoanProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Response.closedloan != null)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
                return Response;
            }
        }
        public GetLoanIdResponse Get(GetloanidRequest Request)
        {
            GetLoanIdResponse Response = new GetLoanIdResponse();
            try
            {
                string query = string.Empty;
                query = "select t.loan_id from MANA0809.PL_LOAN_MASTER t where t.customer_id='" + Request.Cust_id + "'";
                Response.LoanIdList = objDbConnectionHandler.GetRecords<LoanIdProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Response.LoanIdList.Count > 0)
                {
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
                return Response;
            }
        }
    }
}
