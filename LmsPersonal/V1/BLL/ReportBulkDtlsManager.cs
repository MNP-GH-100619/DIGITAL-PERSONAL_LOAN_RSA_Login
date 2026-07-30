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
    public class ReportBulkDtlsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ReportBulkDtlsResponse GetBulkReportDtls(ReportBulkDtlsRequest Request)
        {
            ReportBulkDtlsResponse Response = new ReportBulkDtlsResponse();
            try
            {
                string query = string.Empty;
                query = "select t.cust_id loanid,t.eligibility_updated_date loan_date,t.eligibility_amount,t.customer_category payment_mode,t.customer_profile remarks from TBL_CUSTOMERLOAN_BULK_DTL t where t.firm_id=4 and t.eligibility_updated_date between to_date('"+Request.fromdt+ "','dd/mm/yyyy') and to_date('" + Request.todt + "','dd/mm/yyyy')";
                List<ReportBulkDtlsProperties> DataList = objDbConnectionHandler.GetRecords<ReportBulkDtlsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (DataList != null)
                {
                    Response.DataList = DataList;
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
