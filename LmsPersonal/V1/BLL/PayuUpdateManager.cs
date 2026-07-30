using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Response;
using DataAccessLibrary;
using Dapper;
using Microsoft.Extensions.Configuration;
using LMSAPI.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.Models.Request;
using System.Data;
using Oracle.ManagedDataAccess.Client;
namespace LMSAPI.V1.BLL
{
    public class PayuUpdateManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       
    
        public PayuUpdateResponse GetPayuUpdateData(PayuUpdateRequest _payuUpdateRequest)
        {
            PayuUpdateResponse payuUpdateResponse = new PayuUpdateResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select t1.loan_id,t1.amount,t2.customer_name,t2.loan_date,t2.customer_id from tbl_payu_tran_track t1,pl_loan_master t2 where t1.loan_id = t2.loan_id and t1.amount = " + _payuUpdateRequest.TRAN_AMT + " and t1.payu_tra_id = '" + _payuUpdateRequest.PAYU_TRA_ID + "' and (t1.status = 0 or t1.status is null)";
                List<PayuUpdateProperties> payuUpdateList = objDbConnectionHandler.GetRecords<PayuUpdateProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payuUpdateList.Count() > 0)
                {
                    payuUpdateResponse.payuUpdateList = payuUpdateList;
                    payuUpdateResponse.status.code = APIStatus.success;
                    payuUpdateResponse.status.message = "Success";
                    payuUpdateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    payuUpdateResponse.status.code = APIStatus.no_Data_Found;
                    payuUpdateResponse.status.message = "No Data Found/Already updated";
                    payuUpdateResponse.status.flag = ProcessStatus.success;
                }               
            }
            catch (Exception ex)
            {
                payuUpdateResponse.status.flag = ProcessStatus.failed;
                payuUpdateResponse.status.code = APIStatus.exception;
                payuUpdateResponse.status.message = ex.Message;
            }
            return payuUpdateResponse;
        }
      
    }
}
