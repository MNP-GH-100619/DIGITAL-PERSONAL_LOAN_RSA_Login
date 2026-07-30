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
using LmsPersonal.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Response;

namespace LMSAPI.V1.BLL
{
    public class InstCollectionManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        //GeneralUtility generalUtility = new GeneralUtility();
        //AppConfiguration appConfiguration = new AppConfiguration();
        public InstCollectionResponse AddInstCollection(InstCollectionRequest _instCollectionRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _instCollectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 14);
                param1.Add("LoanId", _instCollectionRequest.LOAN_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("CollectionAmt", _instCollectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _instCollectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
               // param1.Add("Valuedate", _instCollectionRequest.VALUEDT, DbType.String, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_pl_loan_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');

                    SMSDataRequest smsRequest = new SMSDataRequest();
                    SMSDataManager sMSDataManager = new SMSDataManager();
                    SMSDataResponse sMSDataResponse = new SMSDataResponse();
                    smsRequest.MobileNo = custDetails[2];
                    smsRequest.FirmId = 1;
                    smsRequest.SMSId = 3;
                    smsRequest.LoanID = Convert.ToString(_instCollectionRequest.LOAN_ID);
                    smsRequest.CustomerID = _instCollectionRequest.CUST_ID;
                    smsRequest.CustomerName = custDetails[1];
                    smsRequest.TraDt = "01/AUG/1947";
                    smsRequest.Amount = _instCollectionRequest.COLLECTION_AMT;
                    sMSDataResponse = sMSDataManager.sendSMS(smsRequest);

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
        public InstCollectionResponse AddTopup(TopupRequest _topupRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _topupRequest.CUST_ID, DbType.String, ParameterDirection.Input, 14);
                param1.Add("LoanId", _topupRequest.LOAN_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("TopUpAmt", _topupRequest.TOPUP_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("SchemeID", _topupRequest.SCHEME_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("Tenure", _topupRequest.TENURE, DbType.Int32, ParameterDirection.Input);
                param1.Add("schemeDtl", _topupRequest.SCHEME_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_pl_loan_Topup", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                instCollectionResponse.outputMessage = strings;
                instCollectionResponse.status.code = APIStatus.success;
                instCollectionResponse.status.message = "Success";
                instCollectionResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = ex.Message;
            }
            return instCollectionResponse;
        }
        public InstCollectionResponse AddLoanConfirmation(LoanConfirmationRequest _loanConfirmationRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _loanConfirmationRequest.CUST_ID, DbType.String, ParameterDirection.Input, 14);
                param1.Add("LoanAmt", _loanConfirmationRequest.LOAN_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("SchemeID", _loanConfirmationRequest.SCHEME_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("InterestRate", _loanConfirmationRequest.INTEREST_RATE, DbType.Decimal, ParameterDirection.Input);
                param1.Add("SchemeDtls", _loanConfirmationRequest.SCHEME_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("PaymentDtls", _loanConfirmationRequest.PAYMENT_DTL, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("TypeId", _loanConfirmationRequest.TYPE_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("lms_los.Sp_pl_loan_confirmation", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('~');
                    SMSDataRequest smsRequest = new SMSDataRequest();
                    SMSDataManager sMSDataManager = new SMSDataManager();
                    SMSDataResponse sMSDataResponse = new SMSDataResponse();
                    smsRequest.MobileNo = custDetails[2];
                    smsRequest.FirmId = 1;
                    smsRequest.SMSId = 1;
                    smsRequest.LoanID = custDetails[0];
                    smsRequest.CustomerID = _loanConfirmationRequest.CUST_ID;
                    smsRequest.CustomerName = custDetails[1];
                    smsRequest.TraDt = "01/AUG/1947";
                    smsRequest.Amount = _loanConfirmationRequest.LOAN_AMOUNT;
                    sMSDataResponse = sMSDataManager.sendSMS(smsRequest);

                    smsRequest.MobileNo = custDetails[2];
                    smsRequest.FirmId = 1;
                    smsRequest.SMSId = 2;
                    smsRequest.LoanID = custDetails[0];
                    smsRequest.CustomerID = _loanConfirmationRequest.CUST_ID;
                    smsRequest.CustomerName = custDetails[1];
                    smsRequest.TraDt = "01/AUG/1947";
                    smsRequest.Amount = _loanConfirmationRequest.LOAN_AMOUNT;
                    sMSDataResponse = sMSDataManager.sendSMS(smsRequest);

                    instCollectionResponse.outputMessage = strings;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success!";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.outputMessage = strings;
                    instCollectionResponse.status.code = APIStatus.exception;
                    instCollectionResponse.status.message = "Failed!";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                //try
                //{
                //    DisbursementManager disbursementManager = new DisbursementManager();
                //    List<BankDetailsProperties> bankDetails = new List<BankDetailsProperties>();
                //    bankDetails = disbursementManager.GetBankDetails(_loanConfirmationRequest.CUST_ID).bankList;
                //    if(bankDetails.Count>0)
                //    {

                //        BankDetailsProperties bankDetailsProperties = bankDetails[0];
                //        FDPARequest fDPARequest = new FDPARequest();
                //        fDPARequest.custid = _loanConfirmationRequest.CUST_ID;
                //        fDPARequest.ifsc = bankDetailsProperties.IFSC_CODE;
                //        fDPARequest.accno = bankDetailsProperties.BENEFICIARY_ACCOUNT;
                //        fDPARequest.rec_acc_typ = bankDetailsProperties.ACC_TYPE;
                //        fDPARequest.custname = custDetails[1];
                //        fDPARequest.mobile_no = custDetails[2];
                //        fDPARequest.module_id = "69";
                //        fDPARequest.doc_id = custDetails[0];
                //        fDPARequest.amount = Convert.ToString(_loanConfirmationRequest.LOAN_AMOUNT);
                //        fDPARequest.settl_transid = custDetails[4];
                //        fDPARequest.typestatus = _loanConfirmationRequest.LOAN_AMOUNT>200000 ? "RT" : "NE";
                //        fDPARequest.sftp = "0";
                //        fDPARequest.valuedt =DateTime.Now.ToShortDateString();
                //        fDPARequest.userid = "PL";
                //        fDPARequest.gst_state_id = "0";
                //        string Uri = appConfiguration.BaseUrlGen + "finnonedisbursementpaymentautomation";
                //        FDPAResponse response = generalUtility.InvokePostHttpClient<FDPAResponse, FDPARequest>(fDPARequest, Uri);
                //        if (response.Status== "SUCCESS")
                //        {
                //            smsRequest.MobileNo = custDetails[2];
                //            smsRequest.FirmId = 1;
                //            smsRequest.SMSId =2;
                //            smsRequest.LoanID = custDetails[0];
                //            smsRequest.CustomerID = _loanConfirmationRequest.CUST_ID;
                //            smsRequest.CustomerName = custDetails[1];
                //            smsRequest.TraDt = "";
                //            smsRequest.Amount = _loanConfirmationRequest.LOAN_AMOUNT;
                //            sMSDataManager.sendSMS(smsRequest);
                //        }

                //        instCollectionResponse.outputMessage = strings;
                //        instCollectionResponse.status.code = APIStatus.success;
                //        instCollectionResponse.status.message = "Success!" + response.Status== "SUCCESS"? "Auto Disbursement Success" : "Auto Disbursement Failed";
                //        instCollectionResponse.status.flag = ProcessStatus.success;
                //    }
                //    else
                //    {
                //        instCollectionResponse.outputMessage = strings;
                //        instCollectionResponse.status.code = APIStatus.success;
                //        instCollectionResponse.status.message = "Success! Bank Account Details not found for Auto DIsbursement";
                //        instCollectionResponse.status.flag = ProcessStatus.success;
                //    }

                //}
                //catch(Exception ex)
                //{
                //    instCollectionResponse.outputMessage = strings;
                //    instCollectionResponse.status.code = APIStatus.success;
                //    instCollectionResponse.status.message = "Success!" + "Auto Disbursement Failed";
                //    instCollectionResponse.status.flag = ProcessStatus.success;
                //}


            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = ex.Message;
            }
            return instCollectionResponse;
        }
        public LoanDetailsResponse GetLoanDetails(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
              //  string query = string.Empty;

                string loanData = objDbConnectionHandler.GetRecord<string>("select lms_los.fn_pl_LoanDtls(" + _loanGetDataRequest.LOAN_ID + "," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);



                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('|');
                    List<LoanDetailsProperties> loanDetailsList = new List<LoanDetailsProperties>();
                    LoanDetailsProperties loanDetailsProperties = new LoanDetailsProperties();
                    loanDetailsProperties.NEXT_INSTALLMENT = Convert.ToDecimal(loanDetails[0]);
                    loanDetailsProperties.LATE_FEE = Convert.ToDecimal(loanDetails[1]);
                    loanDetailsProperties.OTHER_CHARGES = Convert.ToDecimal(loanDetails[2]);
                    loanDetailsProperties.CURRENT_DUE = Convert.ToDecimal(loanDetails[3]);
                    loanDetailsProperties.AMT_TO_BE_PAID = Convert.ToDecimal(loanDetails[4]);
                    loanDetailsProperties.DUE_DATE = Convert.ToDateTime(loanDetails[5]);
                    loanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    loanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(loanDetails[7]);
                    loanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(loanDetails[8]);
                    loanDetailsList.Add(loanDetailsProperties);
                    loanDetailsResponse.loanDetailsList = loanDetailsList;
                    loanDetailsResponse.status.code = APIStatus.success;
                    loanDetailsResponse.status.message = "Success";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDetailsResponse.status.code = APIStatus.no_Data_Found;
                    loanDetailsResponse.status.message = "No Data Found";
                    loanDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDetailsResponse.status.flag = ProcessStatus.failed;
                loanDetailsResponse.status.code = APIStatus.exception;
                loanDetailsResponse.status.message = ex.Message;
            }
            return loanDetailsResponse;
        }
        public CustomerListResponse GetCustomerPhoneNo(string customerID)
        {
            CustomerListResponse customerListResponse = new CustomerListResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select phone2 from mana0809.customer where cust_id = '" + customerID + "'";
                string phoneno = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                customerListResponse.PHONE_NO = phoneno;
                customerListResponse.status.code = APIStatus.success;
                customerListResponse.status.message = "Success";
                customerListResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                customerListResponse.status.code = APIStatus.internalexception;
                customerListResponse.status.message = ex.Message;
                customerListResponse.status.flag = ProcessStatus.failed;

            }
            return customerListResponse;
        }
        public LoanSearchResponse GetLoanData(LoanSearchRequest loanSearchRequest)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                {
                    // query = "select t.loan_id loan_id,t.customer_id,t.customer_name customer_name, t.loan_amount loan_amount, t.loan_date loan_date from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";

                    query = "select t.loan_id loan_id,t.customer_id CUST_ID,t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE from mana0809.pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')  order by t.customer_name";

                   // query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a,lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and t.loan_status <> 0 and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.loan_id=r.loan_no order by t.customer_name";

                }
                else if (loanSearchRequest.SEARCH_TYPE == "PHONE2")
                {
                    query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from  mana0809.pl_loan_master t,pl_customer a, mana0809.customer p  where a.customer_id = t.customer_id and p.cust_id= a.customer_id and t.loan_status <> 0  and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                    //query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a, mana0809.customer p, lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and p.cust_id = a.customer_id and t.loan_status <> 0 and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = r.loan_no order by t.customer_name";

                }
                else
                {
                    //   query = "select t.loan_id loan_id,t.customer_id, t.customer_name customer_name,  t.loan_amount loan_amount, t.loan_date loan_date from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                    query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from  mana0809.pl_loan_master t,pl_customer a  where a.customer_id = t.customer_id and  t.loan_status <> 0  and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                    //query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a,lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and t.loan_status <> 0 and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = r.loan_no order by t.customer_name;";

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
        public CommonMasterReponse GetSearchData()
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            try
            {
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 127;

                List<CommonMasterProperties> searchList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                if (searchList!=null)
                {
                    commonMasterReponse.commonDataList = searchList;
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

        public PaymentModeResponse GetPaymentModes(getPaymentModesRequest request)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            string query = string.Empty;
            try
            {
                if (request.flag == 1)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id in(1,3) and  product_id = " + request.product_id + " order by t1.PAYMENT_MODE";

                }
                else
                {
                    query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where product_id = " + request.product_id + " order by t1.PAYMENT_MODE";


                }
                // query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                //List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                //LoansManager loansManager = new LoansManager();
                //FirmRequest firmRequest = new FirmRequest();
                //firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                //List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<PaymentModeProperties> payModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payModeList.Count() > 0)// || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    //   paymentModeResponse.statusList = statusList;
                    //  paymentModeResponse.accountNoList = accountList;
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
        public SubAccountSearchResponse GetSubAccountList(SubAccountSearchRequest _subAccountSearchRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            SubAccountSearchResponse subAccountSearchResponse = new SubAccountSearchResponse();
            try
            {
                List<SubAccountSearchProperties> subAccountList = loansManager.GetSubAccountList(_subAccountSearchRequest).accountList;

                if (subAccountList.Count() > 0)
                {
                    subAccountSearchResponse.accountList = subAccountList;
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
        public InstCollectionResponse AddInstCollectionBranch(InstCollectionRequest _instCollectionRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _instCollectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 14);
                param1.Add("LoanId", _instCollectionRequest.LOAN_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("CollectionAmt", _instCollectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _instCollectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                // param1.Add("Valuedate", _instCollectionRequest.VALUEDT, DbType.String, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_pl_loan_Collection_br", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');

                    SMSDataRequest smsRequest = new SMSDataRequest();
                    SMSDataManager sMSDataManager = new SMSDataManager();
                    SMSDataResponse sMSDataResponse = new SMSDataResponse();
                    smsRequest.MobileNo = custDetails[2];
                    smsRequest.FirmId = 1;
                    smsRequest.SMSId = 3;
                    smsRequest.LoanID = Convert.ToString(_instCollectionRequest.LOAN_ID);
                    smsRequest.CustomerID = _instCollectionRequest.CUST_ID;
                    smsRequest.CustomerName = custDetails[1];
                    smsRequest.TraDt = "01/AUG/1947";
                    smsRequest.Amount = _instCollectionRequest.COLLECTION_AMT;
                    sMSDataResponse = sMSDataManager.sendSMS(smsRequest);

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
        public LoanSearchResponse getallLoanDetails(LoanSearchRequest loanSearchRequest)
        {
            LoanSearchResponse loanSearchResponse = new LoanSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                if (loanSearchRequest.flag == 2)
                {

                    string query = string.Empty;
                    if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                    {
                        // query = "select t.loan_id loan_id,t.customer_id CUST_ID,t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id   and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')  order by t.customer_name";
                        query = "select * from lms_los.vw_get_coll_reversal_approval v  where " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')";
                    }
                    else if (loanSearchRequest.SEARCH_TYPE == "PHONE2")
                    {
                        // query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a, mana0809.customer p  where a.customer_id = t.customer_id and p.cust_id= a.customer_id   and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                        query = "select * from lms_los.vw_get_coll_reversal_approval v  where " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')";
                    }
                    else
                    {
                        // query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a  where a.customer_id = t.customer_id   and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                        query = "select * from lms_los.vw_get_coll_reversal_approval v  where " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')";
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
                else
                {
                    string query = string.Empty;
                    if (loanSearchRequest.SEARCH_TYPE == "LOAN_ID")
                    {
                         query = "select t.loan_id loan_id,t.customer_id CUST_ID,t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id   and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')  order by t.customer_name";
                        //query = "select * from lms_los.vw_get_coll_reversal_approval v  where " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')";
                    }
                    else if (loanSearchRequest.SEARCH_TYPE == "PHONE2")
                    {
                         query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a, mana0809.customer p  where a.customer_id = t.customer_id and p.cust_id= a.customer_id   and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                       // query = "select * from lms_los.vw_get_coll_reversal_approval v  where " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')";
                    }
                    else
                    {
                         query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a  where a.customer_id = t.customer_id   and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                      //  query = "select * from lms_los.vw_get_coll_reversal_approval v  where " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')";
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
            }
            catch (Exception ex)
            {
                loanSearchResponse.status.flag = ProcessStatus.failed;
                loanSearchResponse.status.code = APIStatus.exception;
                loanSearchResponse.status.message = ex.Message;
            }
            return loanSearchResponse;

        }
    }
}
