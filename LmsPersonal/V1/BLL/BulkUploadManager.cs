using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using LmsPersonal.V1.Models.Properties;
using DataAccessLibrary;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using Dapper;
using System.Data;
using LMSAPI.V1.Models.Properties;
using System.Globalization;

namespace LmsPersonal.V1.BLL
{
    public class BulkUploadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CustomerUploadResponse CustomerDetailsUpload(CustomerUploadRequest request)
        {
            CustomerUploadResponse response = new CustomerUploadResponse();
            List<string> _CMD = new List<string>();
            try
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 135 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                for (int i = 0; i < request.custdetails.Count(); i++)
                {
                    //_CMD.Add("insert into TBL_CUSTOMERLOAN_BULK_DTL(EXCEL_ID,firm_id,branch_id,Cust_Id,CUSTOMER_NAME,ELIGIBILITY_AMOUNT,INTEREST_RATE,CUSTOMER_CATEGORY,enter_by," +
                    //   "enter_date,RECORD_NUMBER,STATUS_ID) values(" + id + "," + request.firmId + "," + request.branchId + ",'" + request.custdetails[i].CustomerID + "','" + request.custdetails[i].CustomerName + "','" + request.custdetails[i].EligibilityAmount+ "','" + request.custdetails[i].InterestRate + "'," +
                    //   "'" + request.custdetails[i].CustomerCategory + "','" + request.userId + "',sysdate,'" + request.custdetails[i].RECORD_NUMBER + "',0)");

                    _CMD.Add("insert into TBL_CUSTOMERLOAN_BULK_DTL(EXCEL_ID, firm_id, branch_id, Cust_Id, CUSTOMER_NAME, CSM_NAME, EMP_CODE, ELIGIBILITY_AMOUNT, INTEREST_RATE, CUSTOMER_CATEGORY, " +
                            "enter_by,enter_date,RECORD_NUMBER,BUREAU_SCORE,CURRENT_EMI,ELIGIBILITY_UPDATED_DATE,ESTIMATED_INCOME,TENURE,CUSTOMER_PROFILE,STATUS_ID,TEAM_LEADER,PROCESS_FEE,BUREAU_NAME) values(" + id + "," + request.firmId + "," + request.branchId + ",'" + request.custdetails[i].CustomerID + "','" + request.custdetails[i].CustomerName + "','" + request.custdetails[i].CsmName + "','" + request.custdetails[i].EmpCode + "','" + request.custdetails[i].EligibilityAmount + "','" + request.custdetails[i].InterestRate + "'," +
                            "'" + request.custdetails[i].CustomerCategory + "','" + request.userId + "',sysdate,'" + request.custdetails[i].RECORD_NUMBER + "','" + request.custdetails[i].BureauScore + "','" + request.custdetails[i].CurrentEMI + "','" +Convert.ToDateTime (request.custdetails[i].EligibilityupdatedDate ).ToString("dd/MMM/yyyy") + "','" + request.custdetails[i].EstimatedIncome + "','" + request.custdetails[i].TENURE + "','" + request.custdetails[i].CUSTOMERPROFILE + "',0,'"+ request.custdetails[i].teamleader +"','"+ request.custdetails[i].proccessingfee +"','"+ request.custdetails[i].beauroname +"')");
                
                }
                _CMD.Add("update key_master set value=value+1 where key_id = 135 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_customerloan_bulk_upload", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            List<CustomerUploadProperties> bulkProperties = objDbConnectionHandler.GetRecords<CustomerUploadProperties>("select * from TBL_CUSTOMERLOAN_BULK_DTL where EXCEL_ID=" + id, DbConnectionHandler.SQLMode.Query, null);
                            response.custloanProperties = bulkProperties;
                            response.status.code = APIStatus.success;
                            response.status.message = "Uploaded Successfully.Excel Id is " + id;
                            response.status.flag = ProcessStatus.success;
                        }

                        else
                        {
                            response.status.code = APIStatus.exception;
                            response.status.message = custDetails[0];
                            response.status.flag = ProcessStatus.failed;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;

        }
        public CustomerUploadResponse getCustomerLoanUploadDetailsForApproval(getCustomerLoanUploadApprovalRequest request)
        {
            CustomerUploadResponse Response = new CustomerUploadResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select distinct excel_id from TBL_CUSTOMERLOAN_BULK_DTL where status_id=0 and firm_id='" + request.firmId +"' and branch_id='"+ request.branchId +"'";

                List<CustomerUploadProperties> List = objDbConnectionHandler.GetRecords<CustomerUploadProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    Response.custloanProperties = List;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
        public CustomerUploadResponse getCustomerLoanUploadDetails(getCustomerLoanUploadRequest request)
        {
            CustomerUploadResponse Response = new CustomerUploadResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select * from TBL_CUSTOMERLOAN_BULK_DTL where EXCEL_ID=" + request.EXCEL_ID +"";

                List<CustomerUploadProperties> List = objDbConnectionHandler.GetRecords<CustomerUploadProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    Response.custloanProperties = List;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
        public CustomerUploadResponse AddCustomerLoanUploadDetails(CustomerUploadAddRequest request)
        {
            CustomerUploadResponse response = new CustomerUploadResponse();
            List<string> _CMD = new List<string>();
            try
            {
                
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                int id = request.EXCEL_ID;
                param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("Sp_customerloan_bulk_upload", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();

                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                    List<CustomerUploadProperties> bulkProperties = objDbConnectionHandler.GetRecords<CustomerUploadProperties>("select * from TBL_CUSTOMERLOAN_BULK_DTL where EXCEL_ID=" + id, DbConnectionHandler.SQLMode.Query, null);
                    response.custloanProperties = bulkProperties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Approved Successfully";
                    response.status.flag = ProcessStatus.success;
                    }

                    else
                    {
                        response.status.code = APIStatus.exception;
                        response.status.message = custDetails[0];
                        response.status.flag = ProcessStatus.failed;
                    }
                }


            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;

        }
        public CollectionBulkResponse BulkInstallment(CollectionBulkRequest request)
        {
            CollectionBulkResponse response = new CollectionBulkResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string customerid;
                List<string> _CMD = new List<string>();
                _CMD.Clear();



                int cnt = objDbConnectionHandler.GetRecord<int>("select count(*) from tbl_bulk_inst_collection where UPPER(trim(excel_name))=UPPER(trim('" + request.ExcelName + "'))", DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Same Excel Uploaded";
                    response.status.flag = ProcessStatus.failed;

                    return response;
                }

                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 119 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                for (int i = 0; i < request.collections.Count(); i++)
                {
                    if (request.collections[i].custId == null)
                    {
                        customerid = "999";
                    }
                    else
                    {
                        customerid = request.collections[i].custId;
                    }
                    string transactionDate;
                    if (request.collections[i].TRANSACTIONDATE != null)
                    {
                        transactionDate = request.collections[i].TRANSACTIONDATE.ToString();
                       
                        DateTime parsedDateTime;
                        if (DateTime.TryParseExact(transactionDate, "dd/MMM/yyyy",
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out parsedDateTime)) ;                      
                        transactionDate = parsedDateTime.ToString("dd/MMM/yyyy");

                    }
                    else
                    {
                        transactionDate = "";
                    }
                    string depositeDate;
                    if (request.collections[i].DEPOSITDATE != "")
                    {
                        depositeDate = request.collections[i].DEPOSITDATE.ToString();                       
                        DateTime parsedDateTime1;                       
                        if (DateTime.TryParseExact(depositeDate, "dd/MMM/yyyy",
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out parsedDateTime1)) ;

                        
                        depositeDate = parsedDateTime1.ToString("dd/MMM/yyyy");
                    }
                    else
                    {
                        depositeDate = "";
                    }
                    string paymentdl = request.paymentmodeId + "^" + request.ledgerId + "^" + request.subledgerId + "^" + request.collections[i].InstrumentReferenceNumber + "^" + Convert.ToDateTime(request.valueDt).ToString("dd/MMM/yyyy") + "^" + request.firmId + "^" + request.branchId + "^" + request.userId + "^" + transactionDate + "^" + request.collections[i].ReceiptNo + "^" + depositeDate + "^" + request.collections[i].ReceiptPurpose + "^" + request.collections[i].Status + "^" + request.collections[i].Remarks + "^0^''";
                    string TRANSACTIONDATE = request.collections[i].TRANSACTIONDATE;
                    TRANSACTIONDATE = request.collections[i].TRANSACTIONDATE;
                    string DEPOSITDATE = request.collections[i].TRANSACTIONDATE;

                    string qry_check = "select count(*) from tbl_bulk_inst_collection " +
                                       "where LOAN_ID = '" + request.collections[i].loanId + "' " +
                                       "and collection_amt = " + request.collections[i].collAmt + " " +
                                       "and INSTRUMENTREFERENCE = '" + request.collections[i].InstrumentReferenceNumber + "'";
                    int check_count = objDbConnectionHandler.ExecuteScalar<int>(qry_check, DbConnectionHandler.SQLMode.Query, null);
                    int status_id = 1;
                    string exception_remarks = "";
                    if (check_count > 0)
                    {
                        status_id = 0;
                        exception_remarks = "Already collected data";
                    }
                    if (request.collections[i].TRANSACTIONDATE == null || request.collections[i].collAmt == 0)
                    {
                        status_id = 0;
                        string des = null;
                        if (request.collections[i].TRANSACTIONDATE == null)
                        {
                            des = "Date should not be blank ";
                        }
                        if (request.collections[i].collAmt == 0)
                        {
                            des = "Amount should not be blank ";
                        }
                        if (request.collections[i].TRANSACTIONDATE == null && request.collections[i].collAmt == 0)
                        {
                            des = "Date and Amount should not be blank ";
                        }
                        exception_remarks = des;
                    }
                    if (transactionDate.ToString() == "01/Jan/0001")
                    {
                        exception_remarks = "Invalid date format";
                        status_id = 0;
                    }

                    if (depositeDate.ToString() == "01/Jan/0001")
                    {
                        exception_remarks = "Invalid date format";
                        status_id = 0;
                    }
                    _CMD.Add("insert into tbl_bulk_inst_collection(EXCEL_ID," +
                                                                   "FIRM_ID," +
                                                                   "BRANCH_ID," +
                                                                   "CUST_ID," +
                                                                   "LOAN_ID," +
                                                                   "collection_amt," +
                                                                   "payment_dtl," +
                                                                   "ENTER_BY," +
                                                                   "ENTER_DATE," +
                                                                   "INSTRUMENTREFERENCE," +
                                                                   "RECEIPTNO," +
                                                                   "LOANACCOUNTNUMBER," +
                                                                   "PAYMENTMODE," +
                                                                   "RECEIPTPURPOSE," +
                                                                   "STATUS," +
                                                                   "BOUNCECANCELREASON," +
                                                                   "BOUNCECANCELDATE," +
                                                                   "REMARKS," +
                                                                   "DEPOSITDATE," +
                                                                   "RECORDNO," +
                                                                   "TRANSACTIONDATE," +
                                                                   "ACCNUMBER," +
                                                                   "excel_name," +
                                                                   "STATUS_ID," +
                                                                   "EXCEPTION_REMARKS) " +
                                                           "values(" + id + "," +
                                                                   "" + request.firmId + "," +
                                                                   "" + request.branchId + "," +
                                                                   "'" + customerid + "'," +
                                                                   "'" + request.collections[i].loanId + "'," +
                                                                   "" + request.collections[i].collAmt + "," +
                                                                   "'" + paymentdl + "'," +
                                                                   "'" + request.userId + "'," +
                                                                   "sysdate," +
                                                                   "'" + request.collections[i].InstrumentReferenceNumber + "'," +
                                                                   "'" + request.collections[i].ReceiptNo + "'," +
                                                                   "'" + request.collections[i].LoanAccountNumber + "'," +
                                                                   "'" + request.collections[i].PaymentMode + "'," +
                                                                   "'" + request.collections[i].ReceiptPurpose + "'," +
                                                                   "'" + request.collections[i].Status + "'," +
                                                                   "'" + request.collections[i].BounceCancelReason + "'," +
                                                                   "'" + request.collections[i].BounceCancelDate + "'," +
                                                                   "'" + request.collections[i].Remarks + "'," +
                                                                   "'" + DEPOSITDATE + "'," +
                                                                   "'" + request.collections[i].RECORDNO + "'," +
                                                                   "'" + TRANSACTIONDATE + "'," +
                                                                   "'" + request.collections[i].ACCNO + "'," +
                                                                   "'" + request.ExcelName + "'," +
                                                                   "" + status_id + "," +
                                                                   "'" + exception_remarks + "')");
                    //

                    exception_remarks = "";
                }
                _CMD.Add("update key_master set value=value+1 where key_id = 119 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("Sp_insta_bulk_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                            List<CollectionBulkProperties> bulkPropoerties = objDbConnectionHandler.GetRecords<CollectionBulkProperties>("select * from TBL_BULK_INST_COLLECTION where EXCEL_ID=" + id + "", DbConnectionHandler.SQLMode.Query, null);
                           
                            response.bulkProperties = bulkPropoerties;
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.status.flag = ProcessStatus.success;
                        }

                        else
                        {

                            response.status.code = APIStatus.exception;
                            response.status.message = custDetails[0];
                            response.status.flag = ProcessStatus.failed;
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;
        }
    }
}

