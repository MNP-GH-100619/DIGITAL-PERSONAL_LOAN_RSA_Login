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
using LmsPersonal.V1.Models.Properties;

namespace LMSAPI.V1.BLL
{
    public class DisbursementManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public GetDateResponse getDateDetails()
        {
            GetDateResponse getDateResponse = new GetDateResponse();
            DateTime curdate;
            try
            {
                string curDate1;

                curdate = objDbConnectionHandler.GetRecord<DateTime>("select pl_get_date() from dual", DbConnectionHandler.SQLMode.Query, null);
                string version = objDbConnectionHandler.GetRecord<string>("select version_id from pl_version where status_id = 1", DbConnectionHandler.SQLMode.Query, null);
                curDate1 = curdate.ToString("dd/MM/yyyy");
                if (curDate1 != string.Empty)
                {
                    getDateResponse.curDate = curDate1;
                    getDateResponse.appVersion = version;
                    getDateResponse.status.code = APIStatus.success;
                    getDateResponse.status.message = "Success";
                    getDateResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getDateResponse.appVersion = "0";
                    getDateResponse.status.code = APIStatus.no_Data_Found;
                    getDateResponse.status.message = "No Data Found";
                    getDateResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                getDateResponse.appVersion = "0";
                getDateResponse.status.flag = ProcessStatus.failed;
                getDateResponse.status.code = APIStatus.exception;
                getDateResponse.status.message = ex.Message;
            }
            return getDateResponse;
        }

        public CustomerDetailsResponse GetCustomerDetails(CustomerGetRequest _customerGetRequest)
        {
            CustomerDetailsResponse customerDetailsResponse = new CustomerDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;

                string logloan = "select t.loan_id from mana0809.pl_loan_master t where t.customer_id='"+ _customerGetRequest.LOGIN_ID + "'";
                string logloancount= objDbConnectionHandler.GetRecord<string>(logloan, DbConnectionHandler.SQLMode.Query, null);
                string querytoken = "select count(*) from lms_los.pl_login_token_handler t where t.token='"+ _customerGetRequest.token+ "' and t.emp_code='"+logloancount+"'";

                int token_count= objDbConnectionHandler.GetRecord<int>(querytoken, DbConnectionHandler.SQLMode.Query, null);

                if (token_count > 0) {
                string custData = objDbConnectionHandler.GetRecord<string>("select  mana0809.Fn_Cust_DataFill('" + _customerGetRequest.LOGIN_ID + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                decimal bouncecharge = objDbConnectionHandler.GetRecord<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and parmtr_id=1 and module_id=69", DbConnectionHandler.SQLMode.Query, null);
                decimal overdue = objDbConnectionHandler.GetRecord<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and parmtr_id=2 and module_id=69", DbConnectionHandler.SQLMode.Query, null);

                if (custData != null)
                {
                    string[] custDetails = custData.Split('|');
                    List<CustomerDetailsProperties> customerDetailsList = new List<CustomerDetailsProperties>();
                    CustomerDetailsProperties customerDetailsProperties = new CustomerDetailsProperties();
                    SchemeDetailsProperties schemeDetailsProperties = new SchemeDetailsProperties();
                    List<SchemeDetailsProperties> schemeList = new List<SchemeDetailsProperties>();
                    customerDetailsProperties.CUST_ID = custDetails[0];
                    customerDetailsProperties.CUST_NAME = custDetails[1];
                    customerDetailsProperties.APPROVED_AMT = Convert.ToDecimal(custDetails[2]);
                    customerDetailsProperties.OUTSTANDING_AMT = Convert.ToDecimal(custDetails[3]);
                    customerDetailsProperties.TOPUP_AMT = Convert.ToDecimal(custDetails[4]);
                    customerDetailsProperties.ESIGN_FLAG = Convert.ToInt32(custDetails[6]);
                    customerDetailsProperties.Customer_Phone = custDetails[7];
                    customerDetailsProperties.Customer_Bank = custDetails[8];
                    customerDetailsProperties.BankVerifiedFlag = custDetails[9];
                    customerDetailsProperties.BounceCharge = bouncecharge;
                    customerDetailsProperties.OverDueInt = overdue;
                    string loanDtls = custDetails[1];
                    string[] lnDetails = loanDtls.Split('^');
                    decimal loanamount = Convert.ToDecimal(lnDetails[3]);
                    if (loanamount <= 0)
                    {
                        if (customerDetailsProperties.APPROVED_AMT == 0)
                        {
                            customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                            customerDetailsResponse.status.message = "No Approved Loans";
                            customerDetailsResponse.status.flag = ProcessStatus.failed;
                            return customerDetailsResponse;
                        }
                    }
                    if (loanamount > 0)
                    {
                        decimal loanamount1 = loanamount;
                    }
                    else
                    {
                        if (customerDetailsProperties.APPROVED_AMT == 0)
                        {
                            customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                            customerDetailsResponse.status.message = "No Approved Loans";
                            customerDetailsResponse.status.flag = ProcessStatus.failed;
                            return customerDetailsResponse;
                        }
                    }

                string schDtls = custDetails[5];
                string[] schDetails = schDtls.Split('-');
                string[] schemeDetails;
                string[] schemeData;
                if (Convert.ToInt16(schDetails[0]) == 1)
                {
                    schemeDetails = schDetails[1].Split('~');
                    for (int count = 0; count <= schemeDetails.Count() - 1; count++)
                    {
                        schemeData = schemeDetails[count].Split('^');
                        schemeDetailsProperties.ROI = Convert.ToDecimal(schemeData[0]);
                        schemeDetailsProperties.TENURE = Convert.ToInt32(schemeData[1]);
                        schemeDetailsProperties.CALCULATION_TYPE = Convert.ToInt32(schemeData[2]);
                        schemeDetailsProperties.PROCESSING_FEE = Convert.ToDecimal(schemeData[3]);
                        schemeDetailsProperties.SCHEME_ID = Convert.ToInt32(schemeData[4]);
                        schemeDetailsProperties.SCHEME_NAME = Convert.ToString(schemeData[5]);
                        schemeList.Add(schemeDetailsProperties);
                    }
                }
                customerDetailsList.Add(customerDetailsProperties);
                customerDetailsResponse.customerDetailsList = customerDetailsList;
                customerDetailsResponse.schemeDetailsList = schemeList;
                customerDetailsResponse.status.code = APIStatus.success;
                customerDetailsResponse.status.message = "Success";
                customerDetailsResponse.status.flag = ProcessStatus.success;
            }
                else
                {
                customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                customerDetailsResponse.status.message = "No Data Found";
                customerDetailsResponse.status.flag = ProcessStatus.failed;
            }
                }
                else
                {
                    customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                    customerDetailsResponse.status.message = "No Data Found";
                    customerDetailsResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = ex.Message;
            }
            return customerDetailsResponse;
        }
        public CustomerDetailsResponse GetCustomerDetailsByLoanID(CustomerGetRequest _customerGetRequest)
        {
            CustomerDetailsResponse customerDetailsResponse = new CustomerDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string custData = objDbConnectionHandler.GetRecord<string>("select  Fn_Cust_DataFill_By_Loan_Id('" + _customerGetRequest.LOGIN_ID + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                decimal bouncecharge = objDbConnectionHandler.GetRecord<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and parmtr_id=1 and module_id=69", DbConnectionHandler.SQLMode.Query, null);
                decimal overdue = objDbConnectionHandler.GetRecord<decimal>("select t.parmtr_value from general_parameter t where t.firm_id=1 and parmtr_id=2 and module_id=69", DbConnectionHandler.SQLMode.Query, null);

                if (custData != null)
                {
                    string[] custDetails = custData.Split('|');
                    List<CustomerDetailsProperties> customerDetailsList = new List<CustomerDetailsProperties>();
                    CustomerDetailsProperties customerDetailsProperties = new CustomerDetailsProperties();
                    SchemeDetailsProperties schemeDetailsProperties = new SchemeDetailsProperties();
                    List<SchemeDetailsProperties> schemeList = new List<SchemeDetailsProperties>();
                    customerDetailsProperties.CUST_ID = custDetails[0];
                    customerDetailsProperties.CUST_NAME = custDetails[1];
                    customerDetailsProperties.APPROVED_AMT = Convert.ToDecimal(custDetails[2]);
                    customerDetailsProperties.OUTSTANDING_AMT = Convert.ToDecimal(custDetails[3]);
                    customerDetailsProperties.TOPUP_AMT = Convert.ToDecimal(custDetails[4]);
                    customerDetailsProperties.ESIGN_FLAG = Convert.ToInt32(custDetails[6]);
                    customerDetailsProperties.Customer_Phone = custDetails[7];
                    customerDetailsProperties.Customer_Bank = custDetails[8];
                    customerDetailsProperties.BankVerifiedFlag = custDetails[9];
                    customerDetailsProperties.BounceCharge = bouncecharge;
                    customerDetailsProperties.OverDueInt = overdue;
                    string loanDtls = custDetails[1];
                    string[] lnDetails = loanDtls.Split('^');
                    decimal loanamount = Convert.ToDecimal(lnDetails[3]);
                    if (loanamount <= 0)
                    {
                        if (customerDetailsProperties.APPROVED_AMT == 0)
                        {
                            customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                            customerDetailsResponse.status.message = "No Approved Loans";
                            customerDetailsResponse.status.flag = ProcessStatus.failed;
                            return customerDetailsResponse;
                        }
                    }
                    if (loanamount > 0)
                    {
                        decimal loanamount1 = loanamount;
                    }
                    else
                    {
                        if (customerDetailsProperties.APPROVED_AMT == 0)
                        {
                            customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                            customerDetailsResponse.status.message = "No Approved Loans";
                            customerDetailsResponse.status.flag = ProcessStatus.failed;
                            return customerDetailsResponse;
                        }
                    }

                    string schDtls = custDetails[5];
                    string[] schDetails = schDtls.Split('-');
                    string[] schemeDetails;
                    string[] schemeData;
                    if (Convert.ToInt16(schDetails[0]) == 1)
                    {
                        schemeDetails = schDetails[1].Split('~');
                        for (int count = 0; count <= schemeDetails.Count() - 1; count++)
                        {
                            schemeData = schemeDetails[count].Split('^');
                            schemeDetailsProperties.ROI = Convert.ToDecimal(schemeData[0]);
                            schemeDetailsProperties.TENURE = Convert.ToInt32(schemeData[1]);
                            schemeDetailsProperties.CALCULATION_TYPE = Convert.ToInt32(schemeData[2]);
                            schemeDetailsProperties.PROCESSING_FEE = Convert.ToDecimal(schemeData[3]);
                            schemeDetailsProperties.SCHEME_ID = Convert.ToInt32(schemeData[4]);
                            schemeDetailsProperties.SCHEME_NAME = Convert.ToString(schemeData[5]);
                            schemeList.Add(schemeDetailsProperties);
                        }
                    }
                    customerDetailsList.Add(customerDetailsProperties);
                    customerDetailsResponse.customerDetailsList = customerDetailsList;
                    customerDetailsResponse.schemeDetailsList = schemeList;
                    customerDetailsResponse.status.code = APIStatus.success;
                    customerDetailsResponse.status.message = "Success";
                    customerDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                    customerDetailsResponse.status.message = "No Data Found";
                    customerDetailsResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = ex.Message;
            }
            return customerDetailsResponse;
        }

        public CollectionTypeResponse GetTypes(int typeID)
        {
            CollectionTypeResponse collectionTypeResponse = new CollectionTypeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                if (typeID == 1)//collection type
                    query = "select t.type_id,t.type_name from pl_collection_type t where status_id=1";
                else if (typeID == 2)//overdue type
                    query = "select type_id, type_name from pl_overdue_type where status_id = 1";
                else if (typeID == 3)//processing fee type
                    query = "select type_id, type_name from pl_processingFee_type where status_id = 1";
                List<CollectionTypeProperties> collTypeList = objDbConnectionHandler.GetRecords<CollectionTypeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (collTypeList.Count() > 0)
                {
                    collectionTypeResponse.collTypeList = collTypeList;
                    collectionTypeResponse.status.code = APIStatus.success;
                    collectionTypeResponse.status.message = "Success";
                    collectionTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionTypeResponse.status.code = APIStatus.no_Data_Found;
                    collectionTypeResponse.status.message = "No Data Found";
                    collectionTypeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionTypeResponse.status.flag = ProcessStatus.failed;
                collectionTypeResponse.status.code = APIStatus.exception;
                collectionTypeResponse.status.message = ex.Message;
            }
            return collectionTypeResponse;
        }
        public CollectionTypeResponse GetCollectionType(getCollectionTypeRequest request)
        {
            CollectionTypeResponse collectionTypeResponse = new CollectionTypeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
               
                query = "select t.*  from table(pl_CalculationTypeData(" + request.toMonth + "," + request.rowCount + " )) t";
             
                List<CollectionTypeProperties> collTypeList = objDbConnectionHandler.GetRecords<CollectionTypeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (collTypeList.Count() > 0)
                {
                    collectionTypeResponse.collTypeList = collTypeList;
                    collectionTypeResponse.status.code = APIStatus.success;
                    collectionTypeResponse.status.message = "Success";
                    collectionTypeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionTypeResponse.status.code = APIStatus.no_Data_Found;
                    collectionTypeResponse.status.message = "No Data Found";
                    collectionTypeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionTypeResponse.status.flag = ProcessStatus.failed;
                collectionTypeResponse.status.code = APIStatus.exception;
                collectionTypeResponse.status.message = ex.Message;
            }
            return collectionTypeResponse;
        }
        public LoanDetailsResponse GetLoanDetails(LoanGetDataRequest _loanGetDataRequest)
        {
            LoanDetailsResponse loanDetailsResponse = new LoanDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
               // string[] loandatas = _loanGetDataRequest.LOAN_ID.Split('^');
                string loanData = objDbConnectionHandler.GetRecord<string>("select lms_los.fn_pl_LoanDetails('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('|');
                    List<LoanDataProperties> loanDetailsList = new List<LoanDataProperties>();
                    LoanDataProperties loanDataProperties = new LoanDataProperties();
                    loanDataProperties.TOTAL_PAYABLE = Convert.ToDecimal(loanDetails[0]);
                    loanDataProperties.TOTAL_PRINCIPLE = Convert.ToDecimal(loanDetails[1]);
                    loanDataProperties.TOTAL_INTEREST = Convert.ToDecimal(loanDetails[2]);
                    loanDataProperties.TOTAL_OVERDUE = Convert.ToDecimal(loanDetails[3]);
                    loanDataProperties.TOTAL_OTHER_CHARGES = Convert.ToDecimal(loanDetails[4]);
                    loanDataProperties.TOTAL_OUTSTANDING = Convert.ToDecimal(loanDetails[5]);
                    loanDataProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    loanDetailsList.Add(loanDataProperties);
                    loanDetailsResponse.loanDataList = loanDetailsList;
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
        public SchemeDetailsResponse GetSchemeDetails(SchemeGetDataRequest _schemeGetDataRequest)
        {
            SchemeDetailsResponse schemeDetailsResponse = new SchemeDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string schemeData = objDbConnectionHandler.GetRecord<string>("select fn_pl_SchemeDetails('" + _schemeGetDataRequest.CUST_ID + "'," + _schemeGetDataRequest.TYPE_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (schemeData != null)
                {
                    string[] schemeDetails = schemeData.Split('|');
                    List<SchemeDataProperties> schemeDetailsList = new List<SchemeDataProperties>();
                    SchemeDataProperties schemeDataProperties = new SchemeDataProperties();
                    schemeDataProperties.SCHEME_ID = Convert.ToInt32(schemeDetails[0]);
                    schemeDataProperties.SCHEME_NAME = Convert.ToString(schemeDetails[1]);
                    schemeDataProperties.LOAN_AMOUNT = Convert.ToDecimal(schemeDetails[2]);
                    schemeDataProperties.ROI = Convert.ToDecimal(schemeDetails[3]);
                    schemeDataProperties.TENURE = Convert.ToInt32(schemeDetails[4]);                   
                    schemeDetailsList.Add(schemeDataProperties);
                    schemeDetailsResponse.schemeDataList = schemeDetailsList;
                    schemeDetailsResponse.status.code = APIStatus.success;
                    schemeDetailsResponse.status.message = "Success";
                    schemeDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    schemeDetailsResponse.status.code = APIStatus.no_Data_Found;
                    schemeDetailsResponse.status.message = "No Data Found";
                    schemeDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                schemeDetailsResponse.status.flag = ProcessStatus.failed;
                schemeDetailsResponse.status.code = APIStatus.exception;
                schemeDetailsResponse.status.message = ex.Message;
            }
            return schemeDetailsResponse;
        }
        public ApplicationDetailsResponse GetApplicationDetails(ApplicationDetailsGetRequest _applicationDetailsGetRequest)
        {
            ApplicationDetailsResponse applicationDetailsResponse = new ApplicationDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string applicationData = objDbConnectionHandler.GetRecord<string>("select fn_pl_ApplicationDetails('" + _applicationDetailsGetRequest.SCHEME_DTLS + "'," + _applicationDetailsGetRequest.AMOUNT_REQ + "," + _applicationDetailsGetRequest.INTEREST_RATE + "," + _applicationDetailsGetRequest.SCHEME_ID + ",'" + _applicationDetailsGetRequest.CUST_ID + "') from dual", DbConnectionHandler.SQLMode.Query, null);

                if (applicationData != null)
                {
                    string[] applDetails = applicationData.Split('-');
                    List<ApplicationDetailsProperties> applicationDetailsList = new List<ApplicationDetailsProperties>();
                    ApplicationDetailsProperties applicationDetailsProperties = new ApplicationDetailsProperties();
                    applicationDetailsProperties.PROCESSING_FEE_AMOUNT = Convert.ToDecimal(applDetails[0]);
                    applicationDetailsProperties.GST_AMT = Convert.ToDecimal(applDetails[1]);
                    applicationDetailsProperties.NET_AMOUNT = Convert.ToDecimal(applDetails[2]);
                    applicationDetailsProperties.EMI_AMT = Convert.ToDecimal(applDetails[3]);
                    applicationDetailsProperties.INTEREST_AMOUNT = Convert.ToDecimal(applDetails[4]);
                    applicationDetailsProperties.TOTAL_PAYABLE = Convert.ToDecimal(applDetails[5]);
                    applicationDetailsList.Add(applicationDetailsProperties);
                    applicationDetailsResponse.applicationDataList = applicationDetailsList;
                    applicationDetailsResponse.status.code = APIStatus.success;
                    applicationDetailsResponse.status.message = "Success";
                    applicationDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    applicationDetailsResponse.status.code = APIStatus.no_Data_Found;
                    applicationDetailsResponse.status.message = "No Data Found";
                    applicationDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                applicationDetailsResponse.status.flag = ProcessStatus.failed;
                applicationDetailsResponse.status.code = APIStatus.exception;
                applicationDetailsResponse.status.message = ex.Message;
            }
            return applicationDetailsResponse;
        }
        public BankDetailsResponse GetBankDetails(string custID)
        {
            BankDetailsResponse bankDetailsResponse = new BankDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //string query = "select t.ifsc_code,(select s.bankname from neft_bank_mst s where s.ifsc_code=t.ifsc_code) beneficiary_bank,";
                //query += " t.beneficiary_branch,t.beneficiary_account,c.account_name,t.bank_id,t.cust_id ,t.serialno,decode(t.verify_status,";
                //query += " 'T','Approved','F','Pending for Approval') status,c.acc_type from neft_customer t,neft_current_account c where " +
                //         "t.verify_status='T' and t.acc_type=c.acc_type and cust_id='" + custID + "'";
                string query = "select t.ifsc_code,(select s.bankname from neft_bank_mst s where s.ifsc_code = t.ifsc_code) beneficiary_bank, "+
                                " t.beneficiary_branch,t.beneficiary_account,c.account_name,t.bank_id,t.cust_id,t.serialno, "+
                                " decode(t.verify_status, 'T', 'Approved', 'F', 'Pending for Approval') status, c.acc_type,t.BRANCH_ID,b.branch_name "+
                                " from neft_customer t, neft_current_account c,branch_master b where t.verify_status = 'T' "+
                                " and t.acc_type = c.acc_type and b.branch_id = t.BRANCH_ID and cust_id = '" + custID + "'";

                List<BankDetailsProperties> bankList = objDbConnectionHandler.GetRecords<BankDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (bankList.Count() > 0)
                {
                    bankDetailsResponse.bankList = bankList;               
                    bankDetailsResponse.status.code = APIStatus.success;
                    bankDetailsResponse.status.message = "Success";
                    bankDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    bankDetailsResponse.status.code = APIStatus.no_Data_Found;
                    bankDetailsResponse.status.message = "No Data Found";
                    bankDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                bankDetailsResponse.status.flag = ProcessStatus.failed;
                bankDetailsResponse.status.code = APIStatus.exception;
                bankDetailsResponse.status.message = ex.Message;
            }
            return bankDetailsResponse;
        }

        public AgreementResponse GetAgreementDetails(AgreementDataRequest agreementDataRequest)
        {
            AgreementResponse agreementResponse = new AgreementResponse();
            string strOutMsg;
            List<string> cmd = new List<string>();
            try
            {
                string query = "select fn_pl_agreement('" + agreementDataRequest.CustomerID + "') from dual";
                string message = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (message == "-1")
                {
                    agreementResponse.Flag = 2;
                    agreementResponse.AgreementDetails = "";
                }
                else
                {
                    agreementResponse.Flag = 1;
                    agreementResponse.AgreementDetails = message;
                }
                agreementResponse.status.flag = ProcessStatus.success ;
                agreementResponse.status.code = APIStatus.success;
            }
            catch (Exception ex)
            {

                strOutMsg = ex.Message;
                agreementResponse.Flag = 0;
                agreementResponse.AgreementDetails = "";
            }
            return agreementResponse;
        }
        public LoanCancelResponse LoanCancelDetails(LoanCancelRequest objReq)
        {
            LoanCancelResponse objResponse = new LoanCancelResponse();
            try
            {
                int count1 = objDbConnectionHandler.GetRecord<int>(" select count(*) from pl_loan_master t where t.loan_id ='" + objReq.LOAN_ID + "' and t.firm_id =" + objReq.FIRM_ID + "  ", DbConnectionHandler.SQLMode.Query, null);
                if (count1 > 0)
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();
                    int count2= objDbConnectionHandler.GetRecord<int>("select count(*) from pl_loan_master t where t.loan_id ='" + objReq.LOAN_ID + "' and t.loan_status = 0 ", DbConnectionHandler.SQLMode.Query, null);
                    if (count2 > 0)
                    {
                        objResponse.status.flag = ProcessStatus.failed;
                        objResponse.status.message = "This Loan is already settled.";
                        objResponse.status.code = APIStatus.failed;
                        return objResponse;
                    }
                    int count = objDbConnectionHandler.GetRecord<int>(" select count(*) from pl_loancancel_mst t where t.loan_id='" + objReq.LOAN_ID + "' ", DbConnectionHandler.SQLMode.Query, null);
                    if (count > 0)
                    {
                        objResponse.status.flag = ProcessStatus.failed;
                        objResponse.status.message = "The Loan is already requested for cancel.";
                        objResponse.status.code = APIStatus.failed;
                        return objResponse;
                    }
                    string application_id = objDbConnectionHandler.GetRecord<string>(" select t.application_id from pl_loan_master t where t.loan_id ='" + objReq.LOAN_ID + "' and t.firm_id =" + objReq.FIRM_ID + "  ", DbConnectionHandler.SQLMode.Query, null);
                    string str_query = "insert into pl_loancancel_mst(loan_id,firm_id,application_id,customer_id,request_dt,requested_by,reason_comment)" +
                        "values('" + objReq.LOAN_ID + "'," + objReq.FIRM_ID + ",'" + application_id + "','" + objReq.CUST_ID + "',to_date(sysdate),'" + objReq.Request_UserID + "','" + objReq.Reason_ForCancel + "')";
                    int result = objDbConnectionHandler.ExecuteNonQuery(str_query, DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        objResponse.status.flag = ProcessStatus.success;
                        objResponse.status.message = "success";
                        objResponse.status.code = APIStatus.success;
                    }
                    else
                    {
                        objResponse.status.flag = ProcessStatus.failed;
                        objResponse.status.message = "cannot insert";
                        objResponse.status.code = APIStatus.failed;
                    }
                }
                else
                {
                    objResponse.status.flag = ProcessStatus.failed;
                    objResponse.status.message = "invalid CustomerID";
                    objResponse.status.code = APIStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.message = Convert.ToString(ex);
                objResponse.status.code = APIStatus.failed;
            }


            return objResponse;
        }
        public LoanCancelDtlResponse getLoanCancelRequest()
        {
            LoanCancelDtlResponse objResponse = new LoanCancelDtlResponse();
            try
            {
                string str_query = "select t.loan_id,t.firm_id,t.branch_id,t.application_id,t.customer_id,t.reason_comment from pl_loancancel_mst t where t.request_dt is not null and (t.status is null or t.status<>1)";
                List<LoanCancelPoperties> CustomerList = objDbConnectionHandler.GetRecords<LoanCancelPoperties>(str_query, DbConnectionHandler.SQLMode.Query, null);
                if (CustomerList.Count() > 0)
                {
                    objResponse.LoanDetails = CustomerList;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No record found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = Convert.ToString(ex);
                objResponse.status.flag = ProcessStatus.failed;
            }
            return objResponse;
        }
        public LoanCancelApprovalResponse LoanCancelApproval(LoanCancelApprovalRequest objRequest)
        {
            LoanCancelApprovalResponse objResponse = new LoanCancelApprovalResponse();
            try
            {
                int count = objDbConnectionHandler.GetRecord<int>(" select count(*) from pl_loancancel_mst t where t.loan_id='" + objRequest.LOAN_ID + "' and t.customer_id='" + objRequest.CUST_ID + "' and (t.status is null or  t.status <>1)slm", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("Loan_id", objRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 20);
                    param1.Add("firm_id", objRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 10);
                    param1.Add("branch_id", objRequest.Branch_ID, DbType.Int32, ParameterDirection.Input, 10);
                    param1.Add("CustId", objRequest.CUST_ID, DbType.String, ParameterDirection.Input, 20);
                    param1.Add("status", objRequest.Status, DbType.String, ParameterDirection.Input, 1);
                    param1.Add("approved_by", objRequest.Approved_By, DbType.String, ParameterDirection.Input, 20);
                    param1.Add("comments", objRequest.Comment, DbType.String, ParameterDirection.Input, 1000);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 1000);
                    param1.Add("OutputStatus", null, DbType.Int32, ParameterDirection.Output, 10);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_pl_loan_cancelconfirm", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    int a = param1.Get<Int32>("OutputStatus");
                    if (a == 0)
                    {
                        objResponse.status.flag = ProcessStatus.success;
                        string str_query = "update pl_loancancel_mst t set t.VERIFIED_BY ='" + objRequest.Approved_By + "',t.comments='" + objRequest.Comment + "',t.status='" + objRequest.Status + "' where t.loan_id='" + objRequest.LOAN_ID + "' and t.customer_id = '" + objRequest.CUST_ID + "' ";
                        int result = objDbConnectionHandler.ExecuteNonQuery(str_query, DbConnectionHandler.SQLMode.Query, null);
                    }
                    else
                    {
                        objResponse.status.flag = ProcessStatus.failed;
                    }
                    objResponse.status.message = param1.Get<string>("OutputMessage").ToString();
                    objResponse.status.code = APIStatus.success;
                }
                else
                {
                    objResponse.status.flag = ProcessStatus.failed;
                    objResponse.status.message = "Please Enter correct Loan Details";
                    objResponse.status.code = APIStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.flag = ProcessStatus.failed;
                objResponse.status.message = Convert.ToString(ex);
                objResponse.status.code = APIStatus.failed;
            }
            return objResponse;
        }
    }
}
