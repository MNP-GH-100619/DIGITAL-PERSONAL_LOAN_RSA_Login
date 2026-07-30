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
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Request;

namespace LMSAPI.V1.BLL
{
    public class ManualEntryManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CommonMasterReponse GetCommonMasterData(CommonMasterRequest _commonMasterRequest)
        {

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();           
            try
            {
                string query = string.Empty;                
                query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from lms_los.pl_common_master where (status_id = 1 or status_id = 3) and common_dataType_id = " + _commonMasterRequest.COMMON_DATA_TYPE_ID + " order by DESCRIPTION";
                List<CommonMasterProperties> commonDataList = objDbConnectionHandler.GetRecords<CommonMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (commonDataList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = commonDataList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = ex.Message;
            }
            return commonMasterReponse;
        }
        public LoanSearchResponse GetLoanData(LoanSearchRequest _loanSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            string query = string.Empty;
            try
            {
                if (_loanSearchRequest.flag == 1)
                {
                    if (_loanSearchRequest.SEARCH_VALUE == 1 || _loanSearchRequest.SEARCH_VALUE == 3)
                        query = "SELECT t1.cust_id,t1.cust_name,t2.loan_id,t2.loan_date,t2.loan_amount from mana0809.customer t1,pl_loan_master t2 where t1.cust_id = t2.customer_id and t2.loan_status = 0 and " + _loanSearchRequest.SEARCH_TYPE + " like upper('%" + _loanSearchRequest.SEARCH_DATA + "') order by t1.cust_name";
                    else
                        query = "SELECT t1.cust_id,t1.cust_name,t2.loan_id,t2.loan_date,t2.loan_amount from mana0809.customer t1,pl_loan_master t2 where t1.cust_id = t2.customer_id and t2.loan_status = 0 and " + _loanSearchRequest.SEARCH_TYPE + " like upper('" + _loanSearchRequest.SEARCH_DATA + "%') order by t1.cust_name";
                }
                else
                {
                    if (_loanSearchRequest.SEARCH_VALUE == 1 || _loanSearchRequest.SEARCH_VALUE == 3)
                        query = "SELECT t1.cust_id,t1.cust_name,t2.loan_id,t2.loan_date,t2.loan_amount from mana0809.customer t1,pl_loan_master t2 where t1.cust_id = t2.customer_id  and " + _loanSearchRequest.SEARCH_TYPE + " like upper('%" + _loanSearchRequest.SEARCH_DATA + "') order by t1.cust_name";
                    else
                        query = "SELECT t1.cust_id,t1.cust_name,t2.loan_id,t2.loan_date,t2.loan_amount from mana0809.customer t1,pl_loan_master t2 where t1.cust_id = t2.customer_id  and " + _loanSearchRequest.SEARCH_TYPE + " like upper('" + _loanSearchRequest.SEARCH_DATA + "%') order by t1.cust_name";

                }
                List<LoanSearchProperties> loanDataList = objDbConnectionHandler.GetRecords<LoanSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (loanDataList.Count() > 0)
                {
                    loanSearchResponse.loanDataList = loanDataList;
                    loanSearchResponse.status.code = APIStatus.success;
                    loanSearchResponse.status.message = "Success";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanSearchResponse.status.code = APIStatus.no_Data_Found;
                    loanSearchResponse.status.message = "No Data Found";
                    loanSearchResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = ex.Message;
            }
            return loanSearchResponse;
        }
        public AccountSearchResponse GetAccountList(AccountSearchRequest _accountSearchRequest)
        {
            AccountSearchResponse accountSearchResponse = new AccountSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select id,account_no,account_name from pl_accounts_general t where status_id=1";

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
                accountSearchResponse.status.message = ex.Message;
            }
            return accountSearchResponse;
        }
        public InstCollectionResponse AddManualEntry(ManualEntryRequest _manualEntryRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmId", _manualEntryRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("BranchId", _manualEntryRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("LoanId", _manualEntryRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("InputStr", _manualEntryRequest.INPUT_STR, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_Manualentry", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();  
                if (strings !=string.Empty)
                { 
                    instCollectionResponse.outputMessage = strings;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.outputMessage = strings;
                    instCollectionResponse.status.code = APIStatus.exception;
                    instCollectionResponse.status.message = "Failed";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = ex.Message;
            }
            return instCollectionResponse;
        }
        public InstCollectionResponses AddManualEntryData(ManualEntryDataRequest _manualEntryRequest)
        {
            InstCollectionResponses instCollectionResponse = new InstCollectionResponses();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmId", _manualEntryRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("BranchId", _manualEntryRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("TransID", _manualEntryRequest.TRANS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputStr", _manualEntryRequest.INPUT_STR, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("SP_Manualentry_Data", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != string.Empty)
                {
                    instCollectionResponse.outputMessage = strings;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.outputMessage = strings;
                    instCollectionResponse.status.code = APIStatus.exception;
                    instCollectionResponse.status.message = "Failed";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = ex.Message;
            }
            return instCollectionResponse;
        }
    }
}
