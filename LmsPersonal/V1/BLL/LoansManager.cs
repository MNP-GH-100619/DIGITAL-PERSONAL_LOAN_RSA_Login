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


namespace LMSAPI.V1.BLL
{
    public class LoansManager
    {
       
        
        public SubAccountSearchResponse GetSubAccountList(SubAccountSearchRequest _subAccountSearchRequest)
        {
            SubAccountSearchResponse subAccountSearchResponse = new SubAccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select distinct account_no,account_name from subsidary_master t where parent_acc=" + _subAccountSearchRequest.Account_No+" order by account_name";

                List<SubAccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<SubAccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList!=null)
                {
                    subAccountSearchResponse.accountList = accountList;
                    subAccountSearchResponse.status.code = APIStatus.success;
                    subAccountSearchResponse.status.message = "Success";
                    subAccountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    subAccountSearchResponse.status.code = APIStatus.no_Data_Found;
                    subAccountSearchResponse.status.message = "No Data Found";
                    subAccountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                subAccountSearchResponse.status.flag = ProcessStatus.failed;
                subAccountSearchResponse.status.code = APIStatus.exception;
                subAccountSearchResponse.status.message = ex.Message;
            }
            return subAccountSearchResponse;
        }

        public PendingClearanceResponse GetPendingClearanceList(PendingClearanceRequest _pendingClearanceRequest)
        {
            PendingClearanceResponse pendingClearanceResponse = new PendingClearanceResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (_pendingClearanceRequest.SEARCH_DATA == string.Empty || _pendingClearanceRequest.SEARCH_TYPE == string.Empty)
                    query = "select a.payment_mode, t.collection_amount Collection_Amount,t.LOAN_ID,t.RECEIPT_DATE,collection_id from loan_collection_master t, payment_mode a where t.Collection_status = 2 and a.payment_mode_id = t.instrument_id and to_date(receipt_date)=to_date(" + _pendingClearanceRequest.RECEIPT_DATE + ")  and a.payment_mode_id=" + _pendingClearanceRequest.PAYMENT_MODE_ID + " order by a.payment_mode";
                else
                    query = "select a.payment_mode, t.collection_amount Collection_Amount,t.LOAN_ID,t.RECEIPT_DATE,collection_id from loan_collection_master t, payment_mode a where t.Collection_status = 2 and a.payment_mode_id = t.instrument_id and to_date(receipt_date)=to_date(" + _pendingClearanceRequest.RECEIPT_DATE + ")  and a.payment_mode_id=" + _pendingClearanceRequest.PAYMENT_MODE_ID + " order by  a.payment_mode";
                List<PendingClearanceProperties> pendingClearanceList = objDbConnectionHandler.GetRecords<PendingClearanceProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (pendingClearanceList.Count() > 0)
                {
                    pendingClearanceResponse.pendingClearanceList = pendingClearanceList;
                    pendingClearanceResponse.status.code = APIStatus.success;
                    pendingClearanceResponse.status.message = "Success";
                    pendingClearanceResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    pendingClearanceResponse.status.code = APIStatus.no_Data_Found;
                    pendingClearanceResponse.status.message = "No Data Found";
                    pendingClearanceResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                pendingClearanceResponse.status.flag = ProcessStatus.failed;
                pendingClearanceResponse.status.code = APIStatus.exception;
                pendingClearanceResponse.status.message = ex.Message;
            }
            return pendingClearanceResponse;
        }
        public AccountSearchResponse GetAllAccountList(FirmRequest _firmRequest)
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t1.account_no,t1.account_name from account_profile t1,account_Status t2 where t1.account_no = t2.account_no and t2.firm_id = " + _firmRequest.FIRM_ID + " and t2.branch_id = 0 order by t1.account_name";

                List<AccountSearchProperties> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
                {
                    accountSearchResponse.accountList = accountList;
                    accountSearchResponse.status.code = APIStatus.success;
                    accountSearchResponse.status.message = "Success";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    accountSearchResponse.status.code = APIStatus.no_Data_Found;
                    accountSearchResponse.status.message = "No Data Found";
                    accountSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountSearchResponse.status.flag = ProcessStatus.failed;
                accountSearchResponse.status.code = APIStatus.exception;
                accountSearchResponse.status.message = "Internal Server Error";
            }
            return accountSearchResponse;
        }


    }
}
