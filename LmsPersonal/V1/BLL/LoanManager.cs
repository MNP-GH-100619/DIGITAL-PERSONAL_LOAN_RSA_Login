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
    public class LoanManager
    {
        // ------------------------------------payment mode-------------------------------------
        public AccountSearchResponses GetAllAccountList(FirmRequests _firmRequest)
        {
            AccountSearchResponses accountSearchResponse = new AccountSearchResponses();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select t1.account_no,t1.account_name from account_profile t1,account_Status t2 where t1.account_no = t2.account_no and t2.firm_id = " + _firmRequest.FIRM_ID + " and t2.branch_id = 0 order by t1.account_name";

                List<AccountSearchProperty> accountList = objDbConnectionHandler.GetRecords<AccountSearchProperty>(query, DbConnectionHandler.SQLMode.Query, null);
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
        public LoanSearchResponses GetLoanData(LoanSearchRequests loanSearchRequest)
        {
            LoanSearchResponses loanSearchResponse = new LoanSearchResponses();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                // query = "select t.loan_id loan_id, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from loan_master t,customer a, branch_master              b,loan_classification_master c where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and c.LOAN_CLASSIFICATION_ID = nvl(t.LOAN_CLASSIFICATION_ID,0) and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    query = "select t.loan_id loan_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from pl_loan_master t,customer a, branch_master              b where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id and  " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                }
                else
                {
                    query = "select t.loan_id loan_id, t.CUSTOMER_ID, t.customer_name customer_name, a.primary_phone primary_phone, t.loan_amount loan_amount, t.loan_date loan_date, c.description classification, b.branch_name branch_name from pl_loan_master t,customer a, branch_master              b where a.cust_id = t.customer_id and t.loan_status <> 0 and b.branch_id = t.branch_id  and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                }
                List<LoanSearchProperty> loanDataList = objDbConnectionHandler.GetRecords<LoanSearchProperty>(query, DbConnectionHandler.SQLMode.Query, null);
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
        public PaymentModeResponses GetPaymentModes(GeneralRequests _generalRequest, int flag)
        {
            PaymentModeResponses paymentModeResponse = new PaymentModeResponses();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (flag == 1)
                    query = "select t.payment_mode_id,t.payment_mode,t.ledger_id from lms_los.pl_payment_mode t where (t.status_id=1 or t.status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t.payment_mode";
                else
                    query = "select t.payment_mode_id,t.payment_mode,t.ledger_id from lms_los.pl_payment_mode t where (t.status_id=1 or t.status_id = 3) and firm_id = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " and clearance_method=1 order by t.payment_mode";

                List<PaymentModeProperty> paymentModeList = objDbConnectionHandler.GetRecords<PaymentModeProperty>(query, DbConnectionHandler.SQLMode.Query, null);
                if (paymentModeList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = paymentModeList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = ex.Message;
            }
            return paymentModeResponse;
        }
        public SubAccountSearchResponses GetSubAccountList(SubAccountSearchRequests _subAccountSearchRequest)
        {
            SubAccountSearchResponses subAccountSearchResponse = new SubAccountSearchResponses();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;

                query = "select account_no,account_name from lms_los.pl_subsidary_master t where parent_acc=" + _subAccountSearchRequest.Account_No + " and branch_id=" + _subAccountSearchRequest.Branch_ID + " and firm_id=" + _subAccountSearchRequest.Firm_ID + " order by account_name";

                List<SubAccountSearchProperty> accountList = objDbConnectionHandler.GetRecords<SubAccountSearchProperty>(query, DbConnectionHandler.SQLMode.Query, null);
                if (accountList.Count() > 0)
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
    }
}
