using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class NocManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public NocResponse GetNocDetails(NocRequest Request)
        {
            NocResponse Response = new NocResponse();
            try
            {
                string query = string.Empty;
                query = "select max(t.value_dt) from pl_loan_tran t,pl_loan_master l where t.loan_no=l.loan_id and l.loan_status=0 and l.loan_id='" + Request .LOAN_ID+ "'";
                Response.value_dt = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Response.value_dt != null)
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
