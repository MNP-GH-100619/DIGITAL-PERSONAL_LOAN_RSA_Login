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
using System.Security.Cryptography;
using System.IO;
using System.Text;
namespace LMSAPI.V1.BLL
{
    public class ReportManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public AccountStatementResponse GetAccountStatement(AccountStatementRequest _accountStatementRequest)
        {
            AccountStatementResponse accountStatementResponse = new AccountStatementResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                int count = objDbConnectionHandler.GetRecord<Int32>("select count(*) from pl_accounts_general where account_no = " + _accountStatementRequest.ACCOUNT_NO + " and status_id = 1", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    query = "select * from table(pl_AccStatementReportData(" + _accountStatementRequest.LOAN_NO + "," + _accountStatementRequest.ACCOUNT_NO + ",to_date('" + _accountStatementRequest.FROM_DT + "'),to_date('" + _accountStatementRequest.TO_DT + "')))";
                    List<AccountStatementProperties> accountStmtList = objDbConnectionHandler.GetRecords<AccountStatementProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (accountStmtList.Count() > 0)
                    {
                        accountStatementResponse.accountStmtList = accountStmtList;
                        accountStatementResponse.status.code = APIStatus.success;
                        accountStatementResponse.status.message = "Success";
                        accountStatementResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        accountStatementResponse.status.code = APIStatus.no_Data_Found;
                        accountStatementResponse.status.message = "No Data Found";
                        accountStatementResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    accountStatementResponse.status.code = APIStatus.no_Data_Found;
                    accountStatementResponse.status.message = "Account no does not exists";
                    accountStatementResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                accountStatementResponse.status.flag = ProcessStatus.failed;
                accountStatementResponse.status.code = APIStatus.exception;
                accountStatementResponse.status.message = ex.Message;
            }
            return accountStatementResponse;
        }

        public CustomerDetailsPlResponse GetCustomerDetails(CustomerDetailsPlRequest _customerDetailsRequest)
        {
            CustomerDetailsPlResponse customerDetailsResponse = new CustomerDetailsPlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                int count = objDbConnectionHandler.GetRecord<Int32>("select count(*) from pl_loan_master where loan_id = '" + _customerDetailsRequest.LOAN_NO + "'  and firm_id=" + _customerDetailsRequest.FIRM_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    query = "select a.cust_id,a.cust_name as Name,a.house_name,a.locality as ADDRESS_LINE_2,p.pin_code as PINCODE,t.loan_date,t.loan_amount,t.interest_rate,t.tenure,cd.mother_name  mother,a.fat_hus father,sm.state_id stateid from pl_loan_master t,mana0809.customer a,mana0809.post_master p,mana0809.customer_detail cd,mana0809.district_master dm,mana0809.state_master sm where  a.cust_id=t.CUSTOMER_ID and a.pin_serial=p.sr_number and a.cust_id = cd.cust_id and p.district_id = dm.district_id and dm.state_id=sm.state_id and t.loan_id=" + _customerDetailsRequest.LOAN_NO + " and t.firm_id = " + _customerDetailsRequest.FIRM_ID + "";
                    List<CustomerDetailsPlProperties> custList = objDbConnectionHandler.GetRecords<CustomerDetailsPlProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (custList.Count() > 0)
                    {
                        customerDetailsResponse.customerDtlsList = custList;
                        customerDetailsResponse.status.code = APIStatus.success;
                        customerDetailsResponse.status.message = "Success";
                        customerDetailsResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                        customerDetailsResponse.status.message = "No Data Found";
                        customerDetailsResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                    customerDetailsResponse.status.message = "Loan no does not exists";
                    customerDetailsResponse.status.flag = ProcessStatus.success;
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
        public EligibleCustomerListResponse GetEligibleCustomerList()
        {
            EligibleCustomerListResponse eligibleCustomerListResponse = new EligibleCustomerListResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;               
                query = "select b.branch_id,b.branch_name,count(a.customer_id) as CUST_COUNT,sum(a.maxpreapprovedamount) as APPROVED_AMOUNT from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t group by t.cust_id) t,pl_customer a,mana0809.branch_master b where a.customer_id = t.cust_id and t.branch_id = b.branch_id group by b.branch_id,b.branch_name";

                List<EligibleCustomerProperties> eligibleCustList = objDbConnectionHandler.GetRecords<EligibleCustomerProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (eligibleCustList.Count() > 0)
                {
                    eligibleCustomerListResponse.eligibleCustList = eligibleCustList;
                    eligibleCustomerListResponse.status.code = APIStatus.success;
                    eligibleCustomerListResponse.status.message = "Success";
                    eligibleCustomerListResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    eligibleCustomerListResponse.status.code = APIStatus.no_Data_Found;
                    eligibleCustomerListResponse.status.message = "No Data Found";
                    eligibleCustomerListResponse.status.flag = ProcessStatus.success;
                }              
            }
            catch (Exception ex)
            {
                eligibleCustomerListResponse.status.flag = ProcessStatus.failed;
                eligibleCustomerListResponse.status.code = APIStatus.exception;
                eligibleCustomerListResponse.status.message = ex.Message;
            }
            return eligibleCustomerListResponse;
        }
        public CustomerListResponse GetCustomerList(CustomerListRequest _customerListRequest)
        {
            CustomerListResponse customerListResponse = new CustomerListResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;              
                query = "select customer_id,customer_name,maxpreapprovedamount,maxtenure,maxroi,loan_amount,branch_id from (select a.customer_id customer_id,a.customer_name customer_name," +
                    "a.maxpreapprovedamount maxpreapprovedamount,a.maxtenure maxtenure,a.maxroi maxroi,c.loan_amount loan_amount,b.branch_id branch_id from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t " +
                    "group by t.cust_id) t,pl_customer a,mana0809.branch_master b,pl_loan_master c where a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.customer_id = a.customer_id and c.loan_status <> 0 union all select a.customer_id customer_id," +
                    "a.customer_name customer_name,a.maxpreapprovedamount maxpreapprovedamount,a.maxtenure maxtenure,a.maxroi maxroi,0 loan_amount,b.branch_id branch_id from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t group by t.cust_id) t,pl_customer a," +
                    "mana0809.branch_master b where a.customer_id = t.cust_id and t.branch_id = b.branch_id and a.customer_id not in (select customer_id from pl_loan_master c where c.loan_status <> 0)) where branch_id = " + _customerListRequest.BRANCH_ID + "";
                List<CustomerListProperties> customerList = objDbConnectionHandler.GetRecords<CustomerListProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (customerList.Count() > 0)
                {
                    customerListResponse.customerList = customerList;
                    customerListResponse.status.code = APIStatus.success;
                    customerListResponse.status.message = "Success";
                    customerListResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    customerListResponse.status.code = APIStatus.no_Data_Found;
                    customerListResponse.status.message = "No Data Found";
                    customerListResponse.status.flag = ProcessStatus.success;
                }                
            }
            catch (Exception ex)
            {
                customerListResponse.status.flag = ProcessStatus.failed;
                customerListResponse.status.code = APIStatus.exception;
                customerListResponse.status.message = ex.Message;
            }
            return customerListResponse;
        }
        public DisbursementDataResponse GetDisbursementData(DisbursementDataRequest _disbursementRequest)
        {
            DisbursementDataResponse disbursementDataResponse = new DisbursementDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select a.customer_id customer_id,a.customer_name customer_name,c.loan_id,a.maxpreapprovedamount preapprovedamount,c.tenure tenure,c.interest_rate,c.loan_amount loan_amount,to_date(c.loan_date) loan_date," +
                    "b.branch_id branch_id from(select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t group by t.cust_id) t,pl_customer a," +
                    "mana0809.branch_master b,pl_loan_master c where a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.customer_id = a.customer_id and " +
                    "to_date(c.loan_date) >= to_date('" + _disbursementRequest.FROM_DATE.ToShortDateString() + "','MM-dd-yyyy') and to_date(c.loan_date) <= to_date('" + _disbursementRequest.TO_DATE.ToShortDateString() + "','MM-dd-yyyy') and b.branch_id = " + _disbursementRequest.BRANCH_ID + "";
                List<DisbursementDataProperties> disbursementList = objDbConnectionHandler.GetRecords<DisbursementDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (disbursementList.Count() > 0)
                {
                    disbursementDataResponse.disbursementList = disbursementList;
                    disbursementDataResponse.status.code = APIStatus.success;
                    disbursementDataResponse.status.message = "Success";
                    disbursementDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementDataResponse.status.code = APIStatus.no_Data_Found;
                    disbursementDataResponse.status.message = "No Data Found";
                    disbursementDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursementDataResponse.status.flag = ProcessStatus.failed;
                disbursementDataResponse.status.code = APIStatus.exception;
                disbursementDataResponse.status.message = ex.Message;
            }
            return disbursementDataResponse;
        }
        public DisbursementDetailsResponse GetDisbursementDetails(DisbursementDetailsRequest _disbursementDetailsRequest)
        {
            DisbursementDetailsResponse disbursementDetailsResponse = new DisbursementDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string fromDt = Convert.ToDateTime(_disbursementDetailsRequest.FROM_DATE.ToShortDateString()).ToString("dd/MMM/yyyy");
                string toDt = Convert.ToDateTime(_disbursementDetailsRequest.TO_DATE.ToShortDateString()).ToString("dd/MMM/yyyy");
                //query = "select count(c.loan_id) LOAN_COUNT,sum(a.maxpreapprovedamount) preapprovedamount,sum(c.loan_amount) loan_amount,b.branch_id branch_id,b.branch_name from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t" +
                //    " group by t.cust_id) t,pl_customer a,mana0809.branch_master b,pl_loan_master c where a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.customer_id = a.customer_id " +
                //    " and to_date(c.loan_date) >= to_date('" + _disbursementDetailsRequest.FROM_DATE.ToShortDateString() + "','MM-dd-yyyy') and to_date(c.loan_date) <= to_date('" + _disbursementDetailsRequest.TO_DATE.ToShortDateString() + "','MM-dd-yyyy')  group by b.branch_id, b.branch_name";
                query = "select count(c.loan_id) LOAN_COUNT,sum(a.maxpreapprovedamount) preapprovedamount,sum(c.loan_amount) loan_amount,b.branch_id branch_id,b.branch_name from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t" +
                   " group by t.cust_id) t,pl_customer a,mana0809.branch_master b,pl_loan_master c where a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.customer_id = a.customer_id " +
                   " and to_date(c.loan_date) >= to_date('" + fromDt + "') and to_date(c.loan_date) <= to_date('" + toDt + "')  group by b.branch_id, b.branch_name";
                List<DisbursementDetailsProperties> disbursementDtls = objDbConnectionHandler.GetRecords<DisbursementDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (disbursementDtls.Count() > 0)
                {
                    disbursementDetailsResponse.disbursementDtls = disbursementDtls;
                    disbursementDetailsResponse.status.code = APIStatus.success;
                    disbursementDetailsResponse.status.message = "Success";
                    disbursementDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbursementDetailsResponse.status.code = APIStatus.no_Data_Found;
                    disbursementDetailsResponse.status.message = "No Data Found";
                    disbursementDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbursementDetailsResponse.status.flag = ProcessStatus.failed;
                disbursementDetailsResponse.status.code = APIStatus.exception;
                disbursementDetailsResponse.status.message = ex.Message;
            }
            return disbursementDetailsResponse;
        }
        public CollectionDataResponse GetCollectionData(DisbursementDetailsRequest _disbursementDetailsRequest)
        {
            CollectionDataResponse collectionDataResponse = new CollectionDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string fromDt = Convert.ToDateTime(_disbursementDetailsRequest.FROM_DATE.ToShortDateString()).ToString("dd/MMM/yyyy");
                string toDt = Convert.ToDateTime(_disbursementDetailsRequest.TO_DATE.ToShortDateString()).ToString("dd/MMM/yyyy");
                //query = "select count(distinct c.loan_no) as LOAN_COUNT,sum(c.amount) as COLLECTION_AMOUNT,b.branch_id,b.branch_name from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t group by t.cust_id) t,pl_loan_master a,mana0809.branch_master b,pl_loan_tran c where c.account_no=fn_pl_accountno(7) and type='C' and c.contra_no in (fn_pl_accountno(11),fn_pl_accountno(10)) and a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.loan_no = a.loan_id and to_date(c.tra_dt) >= to_date('" + _disbursementDetailsRequest.FROM_DATE.ToShortDateString() + "','MM-dd-yyyy') and to_date(c.tra_dt) <= to_date('" + _disbursementDetailsRequest.TO_DATE.ToShortDateString() + "','MM-dd-yyyy') group by b.branch_id, b.branch_name";
                query = "select count(distinct c.loan_no) as LOAN_COUNT,sum(c.amount) as COLLECTION_AMOUNT,b.branch_id,b.branch_name from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t group by t.cust_id) t,pl_loan_master a,mana0809.branch_master b,pl_loan_tran c where c.account_no=fn_pl_accountno(7) and type='C' and c.contra_no in (fn_pl_accountno(11),fn_pl_accountno(10)) and a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.loan_no = a.loan_id and to_date(c.tra_dt) >= to_date('" + fromDt + "') and to_date(c.tra_dt) <= to_date('" + toDt + "') group by b.branch_id, b.branch_name";
                List<CollectionDataProperties> collectionDtls = objDbConnectionHandler.GetRecords<CollectionDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (collectionDtls.Count() > 0)
                {
                    collectionDataResponse.collectionDtls = collectionDtls;
                    collectionDataResponse.status.code = APIStatus.success;
                    collectionDataResponse.status.message = "Success";
                    collectionDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionDataResponse.status.code = APIStatus.no_Data_Found;
                    collectionDataResponse.status.message = "No Data Found";
                    collectionDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionDataResponse.status.flag = ProcessStatus.failed;
                collectionDataResponse.status.code = APIStatus.exception;
                collectionDataResponse.status.message = ex.Message;
            }
            return collectionDataResponse;
        }

        public CollectionDtlDataResponse GetCollectionDtlData(DisbursementDataRequest _disbursementRequest)
        {
            CollectionDtlDataResponse collectionDtlDataResponse = new CollectionDtlDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select c.loan_no,c.amount COLLECTION_AMOUNT,c.tra_dt,b.branch_id,b.branch_name from (select min(branch_id) branch_id, t.cust_id from mana0809.tbl_online_gl_cust_mst t group by t.cust_id) t,pl_loan_master a,mana0809.branch_master b,pl_loan_tran c where c.account_no=fn_pl_accountno(7) and type='C' and c.contra_no in (fn_pl_accountno(11),fn_pl_accountno(10)) and a.customer_id = t.cust_id and t.branch_id = b.branch_id and c.loan_no = a.loan_id and to_date(c.tra_dt) >= to_date('" + _disbursementRequest.FROM_DATE.ToShortDateString() + "','MM-dd-yyyy') and to_date(c.tra_dt) <= to_date('" + _disbursementRequest.TO_DATE.ToShortDateString() + "','MM-dd-yyyy') and b.branch_id = " + _disbursementRequest.BRANCH_ID + "";
                List<CollectionDtlDataProperties> collectionDataDtls = objDbConnectionHandler.GetRecords<CollectionDtlDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (collectionDataDtls.Count() > 0)
                {
                    collectionDtlDataResponse.collectionDataDtls = collectionDataDtls;
                    collectionDtlDataResponse.status.code = APIStatus.success;
                    collectionDtlDataResponse.status.message = "Success";
                    collectionDtlDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionDtlDataResponse.status.code = APIStatus.no_Data_Found;
                    collectionDtlDataResponse.status.message = "No Data Found";
                    collectionDtlDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionDtlDataResponse.status.flag = ProcessStatus.failed;
                collectionDtlDataResponse.status.code = APIStatus.exception;
                collectionDtlDataResponse.status.message = ex.Message;
            }
            return collectionDtlDataResponse;
        }
        public OutstandingDataResponse GetOutstandingDetails(defaultparam request)
        {
            OutstandingDataResponse outstandingDataResponse = new OutstandingDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select t.loan_id,t.customer_id,t.customer_name,t.loan_date,c.maxpreapprovedamount,t.loan_amount,a.phone1,t.interest_rate,period from pl_loan_master t,mana0809.customer a,(select max(x.to_tenure) period,loan_id from  pl_installment_dtl x group by x.loan_id) b,pl_customer c where c.customer_id=t.customer_id and b.loan_id=t.loan_id and a.cust_id=t.customer_id and t.loan_status<>0";

                List<OutstandingDataProperties> outstandingDtls = objDbConnectionHandler.GetRecords<OutstandingDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (outstandingDtls.Count() > 0)
                {
                    outstandingDataResponse.outstandingDataList = outstandingDtls;
                    outstandingDataResponse.status.code = APIStatus.success;
                    outstandingDataResponse.status.message = "Success";
                    outstandingDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    outstandingDataResponse.status.code = APIStatus.no_Data_Found;
                    outstandingDataResponse.status.message = "No Data Found";
                    outstandingDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                outstandingDataResponse.status.flag = ProcessStatus.failed;
                outstandingDataResponse.status.code = APIStatus.exception;
                outstandingDataResponse.status.message = ex.Message;
            }
            return outstandingDataResponse;
        }

        public DueListResponse GetDueList(DueListrequest _dueListRequest)
        {
            DueListResponse dueListResponse = new DueListResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //query = "select loan_id,customer_id,customer_name,loan_amount LOANAMOUNT,loan_date  LOAN_DATE ,due_date Due_DATE,due_amount DUEAMOUNT,nvl(loan_bal, 0) LOAN_BALANCE,nvl(debt_bal, 0) DEBTORS_BALANCE,phone PHONE1 from (select c.loan_id loan_id," +
                //    "a.customer_id customer_id,a.customer_name customer_name,ct.phone1 phone,c.loan_amount loan_amount,c.loan_date loan_date,t.due_date due_date,b.branch_id branch_id,t.installment_amount due_amount,acl.loan_account loan_bal,acl.debtors_account debt_bal from (select t.installment_amount, t.loan_id, t.due_date " +
                //    "from pl_loan_installment_dtl t) t,pl_customer a left join mana0809.customer ct on a.customer_id = ct.cust_id,mana0809.branch_master b,pl_loan_master c left join pl_customerwise acl on acl.loan_id = c.loan_id  where t.loan_id = c.loan_id " +
                //    "and c.customer_id = a.customer_id and c.loan_status <> 0 and to_date(t.due_date) >= to_date('" + _dueListRequest.FROM_DATE + "','dd/MM/yyyy') and to_date(t.due_date) <= to_date('" + _dueListRequest.TO_DATE + "','dd/MM/yyyy') and c.product_id = " + _dueListRequest.productId + ") where branch_id = " + _dueListRequest.BRANCH_ID + "";
                string fromDt = Convert.ToDateTime(_dueListRequest.FROM_DATE).ToString("dd/MMM/yyyy");
                string toDt = Convert.ToDateTime(_dueListRequest.TO_DATE).ToString("dd/MMM/yyyy");
                query = "select loan_id,customer_id,customer_name,loan_amount LOANAMOUNT,loan_date  LOAN_DATE ,due_date Due_DATE,due_amount DUEAMOUNT,nvl(loan_bal, 0) LOAN_BALANCE,nvl(debt_bal, 0) DEBTORS_BALANCE,phone PHONE1 from (select c.loan_id loan_id," +
                    "a.customer_id customer_id,a.customer_name customer_name,ct.phone1 phone,c.loan_amount loan_amount,c.loan_date loan_date,t.due_date due_date,b.branch_id branch_id,t.installment_amount due_amount,acl.loan_account loan_bal,acl.debtors_account debt_bal from (select t.installment_amount, t.loan_id, t.due_date " +
                    "from pl_loan_installment_dtl t) t,pl_customer a left join mana0809.customer ct on a.customer_id = ct.cust_id,mana0809.branch_master b,pl_loan_master c left join pl_customerwise acl on acl.loan_id = c.loan_id  where t.loan_id = c.loan_id " +
                    "and c.customer_id = a.customer_id and c.loan_status <> 0 and to_date(t.due_date) >= to_date('" + fromDt + "') and to_date(t.due_date) <= to_date('" + toDt + "') and c.product_id = " + _dueListRequest.productId + ") where branch_id = " + _dueListRequest.BRANCH_ID + "";

                List<DueListProperties> dueList = objDbConnectionHandler.GetRecords<DueListProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (dueList.Count() > 0)
                {
                    dueListResponse.DueDataList = dueList;
                    dueListResponse.status.code = APIStatus.success;
                    dueListResponse.status.message = "Success";
                    dueListResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueListResponse.status.code = APIStatus.no_Data_Found;
                    dueListResponse.status.message = "No Data Found";
                    dueListResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueListResponse.status.flag = ProcessStatus.failed;
                dueListResponse.status.code = APIStatus.exception;
                dueListResponse.status.message = ex.Message;
            }
            return dueListResponse;
        }

        public CustomerOutstandingDataResponse GetCustomerWiseOutstanding(CustomerOutstandingListrequest _custoutstandListRequest)
        {
            CustomerOutstandingDataResponse outstandingDataResponse = new CustomerOutstandingDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string fromDt = Convert.ToDateTime(_custoutstandListRequest.FromDATE).ToString("dd/MMM/yyyy");
                
                //query = "select t.loan_id,t.customer_id,t.customer_name,t.loan_date,t.loan_amount,loanbal.LoanBalance LOAN_BALANCE,debtbal.DebtBalance DEBT_BALANCE  from pl_loan_master t, mana0809.customer a,(select sum(decode(type, 'D', amount, -1 * amount))  LoanBalance,tr.loan_no  " +
                //" from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id=6) and to_date(tr.tra_dt)<= to_date('" + _custoutstandListRequest.FromDATE + "','dd/MM/yyyy') group by tr.loan_no) loanbal,(select sum(decode(type, 'D', amount, -1 * amount))  DebtBalance,tr.loan_no " +
                //" from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id=7)  and to_date(tr.tra_dt)<= to_date('" + _custoutstandListRequest.FromDATE + "','dd/MM/yyyy') group by tr.loan_no) debtbal," +
                //" pl_customer c where c.customer_id = t.customer_id  and a.cust_id = t.customer_id  and t.loan_status <> 0  and loanbal.loan_no = t.loan_id   and debtbal.loan_no=t.loan_id   and t.product_id=" + _custoutstandListRequest.productId + "   and t.branch_id=" + _custoutstandListRequest.BRANCH_ID + " order by t.customer_id ";
                query = "select t.loan_id,t.customer_id,t.customer_name,t.loan_date,t.loan_amount,loanbal.LoanBalance LOAN_BALANCE,debtbal.DebtBalance DEBT_BALANCE  from pl_loan_master t, mana0809.customer a,(select sum(decode(type, 'D', amount, -1 * amount))  LoanBalance,tr.loan_no  " +
                " from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id=6) and to_date(tr.tra_dt)<= to_date('" + fromDt + "') group by tr.loan_no) loanbal,(select sum(decode(type, 'D', amount, -1 * amount))  DebtBalance,tr.loan_no " +
                " from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id=7)  and to_date(tr.tra_dt)<= to_date('" + fromDt + "') group by tr.loan_no) debtbal," +
                " pl_customer c where c.customer_id = t.customer_id  and a.cust_id = t.customer_id  and t.loan_status <> 0  and loanbal.loan_no = t.loan_id   and debtbal.loan_no=t.loan_id   and t.product_id=" + _custoutstandListRequest.productId + "   and t.branch_id=" + _custoutstandListRequest.BRANCH_ID + " order by t.customer_id ";
                List<CustomerOutstandingDataProperties> outstandingDtls = objDbConnectionHandler.GetRecords<CustomerOutstandingDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (outstandingDtls.Count() > 0)
                {
                    outstandingDataResponse.custoutstandingDataList = outstandingDtls;
                    outstandingDataResponse.status.code = APIStatus.success;
                    outstandingDataResponse.status.message = "Success";
                    outstandingDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    outstandingDataResponse.status.code = APIStatus.no_Data_Found;
                    outstandingDataResponse.status.message = "No Data Found";
                    outstandingDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                outstandingDataResponse.status.flag = ProcessStatus.failed;
                outstandingDataResponse.status.code = APIStatus.exception;
                outstandingDataResponse.status.message = ex.Message;
            }
            return outstandingDataResponse;
        }
        public DisbursementReportDataResponse GetDisbursementReport(DisbursementReportrequest _disbListRequest)
        {
            DisbursementReportDataResponse disbrtDataResponse = new DisbursementReportDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //query = " select pl.loan_id,pl.customer_name,pl.customer_id,pl.loan_date,(select max(x.to_tenure) period from pl_installment_dtl x where x.loan_id = pl.loan_id) Tenure,pl.loan_amount,(select sum(nvl(cust.loan_account, 0)) outstanding  " +
                //" from pl_customerwise cust where cust.loan_id = pl.loan_id) outstanding,(select sm.state_id from pl_customerwise cust,branch_master bm ,state_master sm   " +
                //" where cust.loan_id = pl.loan_id and cust.branch_id=bm.branch_id and bm.state_id=sm.state_id) stateid  from pl_loan_master pl where to_date(pl.loan_date) >= to_date('" + _disbListRequest.FROM_DATE + "','dd/MM/yyyy') and to_date(pl.loan_date) <= to_date('" + _disbListRequest.TO_DATE + "','dd/MM/yyyy') ";
                string fromDt = Convert.ToDateTime(_disbListRequest.FROM_DATE).ToString("dd/MMM/yyyy");
                string toDt = Convert.ToDateTime(_disbListRequest.TO_DATE).ToString("dd/MMM/yyyy");
                query = " select pl.loan_id,pl.customer_name,pl.customer_id,pl.loan_date,(select max(x.to_tenure) period from pl_installment_dtl x where x.loan_id = pl.loan_id) Tenure,pl.loan_amount,(select sum(nvl(cust.loan_account, 0)) outstanding  " +
                " from pl_customerwise cust where cust.loan_id = pl.loan_id) outstanding,(select sm.state_id from pl_customerwise cust,branch_master bm ,state_master sm   " +
                " where cust.loan_id = pl.loan_id and cust.branch_id=bm.branch_id and bm.state_id=sm.state_id) stateid  from pl_loan_master pl where to_date(pl.loan_date) >= to_date('" + fromDt + "') and to_date(pl.loan_date) <= to_date('" + toDt + "') ";
                if (_disbListRequest.Typeid == 1)
                {
                    query += "order by to_date(pl.loan_date)";
                }
                else if (_disbListRequest.Typeid == 2)
                {
                    query += "order by Tenure";
                }
                else if (_disbListRequest.Typeid == 3)
                {
                    query += "order by stateid";
                }
                List<DisbursementReportDataProperties> disbrptDtls = objDbConnectionHandler.GetRecords<DisbursementReportDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (disbrptDtls.Count() > 0)
                {
                    disbrtDataResponse.disbursementreportList = disbrptDtls;
                    disbrtDataResponse.status.code = APIStatus.success;
                    disbrtDataResponse.status.message = "Success";
                    disbrtDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    disbrtDataResponse.status.code = APIStatus.no_Data_Found;
                    disbrtDataResponse.status.message = "No Data Found";
                    disbrtDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                disbrtDataResponse.status.flag = ProcessStatus.failed;
                disbrtDataResponse.status.code = APIStatus.exception;
                disbrtDataResponse.status.message = ex.Message;
            }
            return disbrtDataResponse;
        }

        public WeeklyReturnReportDataResponse GetWeeklyReturnRBIReport(WeeklyReturnReportrequest _weeklyListRequest)
        {
            WeeklyReturnReportDataResponse weeklyrtDataResponse = new WeeklyReturnReportDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //query = " select loanbal.LoanBalance Outstanding,collectamount.COLLECTION_AMOUNT,billamount.billingamount,InterestRecvd.IntRecvd InterestRecvd,IntAmount.InterestAmount,DisbursedAmount.disbamount DisbursedAmount from   (select (sum(decode(type, 'D', amount, -1 * amount)))/100000 LoanBalance  " +
                //" from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id = 6) and to_date(tr.tra_dt) <=to_date('"+ _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')) loanbal,(select (nvl(sum(c.amount),0))/100000 as COLLECTION_AMOUNT  from pl_loan_master a,   " +
                //" pl_loan_tran c where c.account_no = fn_pl_accountno(7) and type = 'C' and c.contra_no in (fn_pl_accountno(11), fn_pl_accountno(10)) and c.loan_no = a.loan_id and to_date(c.tra_dt) >= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')-7 " +
                //" and to_date(c.tra_dt) < to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy'))collectamount,(select (nvl(sum(c.installment_amount), 0))/100000 as billingamount  from pl_loan_master a,pl_loan_installment_dtl c where c.loan_id = a.loan_id and to_date(c.due_date) > to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy') " +
                //" and to_date(c.due_date) <= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')+7 and a.loan_status=1 )billamount,(select (nvl(sum(c.amount),0))/100000 as IntRecvd  from pl_loan_master a,pl_loan_tran c where c.account_no = fn_pl_accountno(7) and type = 'D'  and c.contra_no in (fn_pl_accountno(8)) and c.loan_no = a.loan_id " +
                //" and to_date(c.tra_dt) >= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')-7  and to_date(c.tra_dt) < to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy'))InterestRecvd,(select (nvl(sum(cinst.interest_amount), 0))/100000 as InterestAmount  from  pl_loan_master a, " +
                //" pl_loan_installment_dtl cinst where cinst.loan_id = a.loan_id and to_date(cinst.due_date) > to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy') and to_date(cinst.due_date) <= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')+7 and a.loan_status=1  )IntAmount,(select (nvl(sum(a.disbursed_amount),0))/100000 as disbamount  from " +
                //" pl_loan_master a where to_date(a.loan_date) >= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')-7 and to_date(a.loan_date) < to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy'))DisbursedAmount";

                //latest bfr date change
                //query = " select loanbal.LoanBalance Outstanding,collectamount.COLLECTION_AMOUNT,billamount.billingamount,InterestRecvd.IntRecvd InterestRecvd,IntAmount.InterestAmount,DisbursedAmount.disbamount DisbursedAmount from   (select (sum(decode(type, 'D', amount, -1 * amount)))/100000 LoanBalance  " +
                //" from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id = 6) and to_date(tr.tra_dt) <=to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')) loanbal,(select (nvl(sum(c.amount),0))/100000 as COLLECTION_AMOUNT  from pl_loan_master a,   " +
                //" pl_loan_tran c where c.account_no = fn_pl_accountno(7) and type = 'C' and c.contra_no in (fn_pl_accountno(11), fn_pl_accountno(10)) and c.loan_no = a.loan_id and to_date(c.tra_dt) > to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')-7 " +
                //" and to_date(c.tra_dt) <= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy'))collectamount,(select (nvl(sum(c.installment_amount), 0))/100000 as billingamount  from pl_loan_master a,pl_loan_installment_dtl c where c.loan_id = a.loan_id and to_date(c.due_date) > to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy') " +
                //" and to_date(c.due_date) <= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')+7 and a.loan_status=1 )billamount,(select fn_pl_interestrecvd(to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy'))/100000 as IntRecvd " +
                //" from dual)InterestRecvd,(select (nvl(sum(cinst.interest_amount), 0))/100000 as InterestAmount  from  pl_loan_master a,pl_loan_installment_dtl cinst where cinst.loan_id = a.loan_id " +
                //" and to_date(cinst.due_date) > to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy') and to_date(cinst.due_date) <= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')+7 and a.loan_status=1  )IntAmount,(select (nvl(sum(a.disbursed_amount),0))/100000 as disbamount  from " +
                //" pl_loan_master a where to_date(a.loan_date) > to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy')-7 and to_date(a.loan_date) <= to_date('" + _weeklyListRequest.FROM_DATE + "','dd/MM/yyyy'))DisbursedAmount";
                string fromDt = Convert.ToDateTime(_weeklyListRequest.FROM_DATE).ToString("dd/MMM/yyyy");
                
                query = " select loanbal.LoanBalance Outstanding,collectamount.COLLECTION_AMOUNT,billamount.billingamount,InterestRecvd.IntRecvd InterestRecvd,IntAmount.InterestAmount,DisbursedAmount.disbamount DisbursedAmount from   (select (sum(decode(type, 'D', amount, -1 * amount)))/100000 LoanBalance  " +
               " from pl_loan_tran tr where account_no in (select g.account_no from pl_accounts_general g where id = 6) and to_date(tr.tra_dt) <=to_date('" + fromDt + "')) loanbal,(select (nvl(sum(c.amount),0))/100000 as COLLECTION_AMOUNT  from pl_loan_master a,   " +
               " pl_loan_tran c where c.account_no = fn_pl_accountno(7) and type = 'C' and c.contra_no in (fn_pl_accountno(11), fn_pl_accountno(10)) and c.loan_no = a.loan_id and to_date(c.tra_dt) > to_date('" + fromDt + "')-7 " +
               " and to_date(c.tra_dt) <= to_date('" + fromDt + "'))collectamount,(select (nvl(sum(c.installment_amount), 0))/100000 as billingamount  from pl_loan_master a,pl_loan_installment_dtl c where c.loan_id = a.loan_id and to_date(c.due_date) > to_date('" + fromDt + "') " +
               " and to_date(c.due_date) <= to_date('" + fromDt + "')+7 and a.loan_status=1 )billamount,(select fn_pl_interestrecvd(to_date('" + fromDt + "'))/100000 as IntRecvd " +
               " from dual)InterestRecvd,(select (nvl(sum(cinst.interest_amount), 0))/100000 as InterestAmount  from  pl_loan_master a,pl_loan_installment_dtl cinst where cinst.loan_id = a.loan_id " +
               " and to_date(cinst.due_date) > to_date('" + fromDt + "') and to_date(cinst.due_date) <= to_date('" + fromDt + "')+7 and a.loan_status=1  )IntAmount,(select (nvl(sum(a.disbursed_amount),0))/100000 as disbamount  from " +
               " pl_loan_master a where to_date(a.loan_date) > to_date('" + fromDt + "')-7 and to_date(a.loan_date) <= to_date('" + fromDt + "'))DisbursedAmount";
                List<WeeklyReturnReportDataProperties> weekrptDtls = objDbConnectionHandler.GetRecords<WeeklyReturnReportDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (weekrptDtls.Count() > 0)
                {
                    weeklyrtDataResponse.weeklyreturnreportList = weekrptDtls;
                    weeklyrtDataResponse.status.code = APIStatus.success;
                    weeklyrtDataResponse.status.message = "Success";
                    weeklyrtDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    weeklyrtDataResponse.status.code = APIStatus.no_Data_Found;
                    weeklyrtDataResponse.status.message = "No Data Found";
                    weeklyrtDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                weeklyrtDataResponse.status.flag = ProcessStatus.failed;
                weeklyrtDataResponse.status.code = APIStatus.exception;
                weeklyrtDataResponse.status.message = ex.Message;
            }
            return weeklyrtDataResponse;
        }

        public ArbitrationReportDataResponse getArbitrationReport(ArbitrationReportrequest _arbListRequest)
        {
            ArbitrationReportDataResponse arbitDataResponse = new ArbitrationReportDataResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select d.*,pm.product_name loan from lms_los.duedetails d, product_master pm, pl_loan_master pl where pm.product_id = pl.product_id and d.loan_id=pl.loan_id and d.loan_id='" + _arbListRequest.LOAN_NO + "'  ";

                List<ArbitrationReportDataProperties> arbrptDtls = objDbConnectionHandler.GetRecords<ArbitrationReportDataProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (arbrptDtls.Count() > 0)
                {
                    arbitDataResponse.arbitrationreportList = arbrptDtls;
                    arbitDataResponse.status.code = APIStatus.success;
                    arbitDataResponse.status.message = "Success";
                    arbitDataResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    arbitDataResponse.status.code = APIStatus.no_Data_Found;
                    arbitDataResponse.status.message = "No Data Found";
                    arbitDataResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                arbitDataResponse.status.flag = ProcessStatus.failed;
                arbitDataResponse.status.code = APIStatus.exception;
                arbitDataResponse.status.message = ex.Message;
            }
            return arbitDataResponse;
        }

        public CustomerDetailsGetResponse getCustomerDetailsByCustomerid(CustomerDetailsGetRequest _customerDetailsRequest)
        {
            CustomerDetailsGetResponse customerDetailsResponse = new CustomerDetailsGetResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
               
                    query = "select c.name  as Name,c.phone1,c.phone2 mobile,cd.mother_name mother,c.fat_hus father,c.house_name house,c.locality,c.pin_serial pinserial,pm.pin_code pincode,sm.state_id stateid,sm.state_name state,pm.post_office PostOffice,dm.district_name district,c.house_name||','||c.locality||','||pm.post_office||','||pm.pin_code||','||dm.district_name||','||sm.state_name address " +
                    " from mana0809.customer c, mana0809.customer_detail cd,mana0809.post_master pm,mana0809.district_master dm,mana0809.state_master sm where c.cust_id = '" + _customerDetailsRequest.customerid + "'  and c.cust_id = cd.cust_id  and c.pin_serial=pm.sr_number and pm.district_id=dm.district_id and dm.state_id=sm.state_id";
                    List<CustomerDetailsGetProperties> custList = objDbConnectionHandler.GetRecords<CustomerDetailsGetProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (custList.Count() > 0)
                    {
                        customerDetailsResponse.customerDtlsGetList = custList;
                        customerDetailsResponse.status.code = APIStatus.success;
                        customerDetailsResponse.status.message = "Success";
                        customerDetailsResponse.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                        customerDetailsResponse.status.message = "No Data Found";
                        customerDetailsResponse.status.flag = ProcessStatus.success;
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
    }
}
