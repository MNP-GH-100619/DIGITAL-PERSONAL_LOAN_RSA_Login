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
    
    public class EnachBulkUploadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public EnachBulkUploadResponse EnachBulkUpload(EnachBulkUploadRequest request)
        {
            EnachBulkUploadResponse response = new EnachBulkUploadResponse();
            List<string> _CMD = new List<string>();
            try
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from lms_los.key_master where key_id = 136 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);

                for (int i = 0; i < request.custdetails.Count(); i++)
                {
                  

                    _CMD.Add("insert into lms_los.TBL_ENACH_BULK_DTL(excel_id, mandate_id, customer_name, loan_id, installment_amount, transaction_type, interest_amount, late_fee, due_date, firm_id, " +
                            "branch_id,enter_by,enter_date) values(" + id + ",'" + request.custdetails[i].Mandate_ID + "','" + request.custdetails[i].Customer_Name + "','" + request.custdetails[i].Loan_Id + "','" + request.custdetails[i].Installment_Amount + "','" + request.custdetails[i].transaction_type + "','" + request.custdetails[i].Interest_Amount + "','" + request.custdetails[i].Late_Fee + "','" + Convert.ToDateTime(request.custdetails[i].Due_Date).ToString("dd/MMM/yyyy") + "'," +
                            "" + request.firmId+ "," + request.branchId + ",'"+request.userId+"',sysdate)");

                }
                _CMD.Add("update lms_los.key_master set value=value+1 where key_id = 136 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    //string strings;
                    //DynamicParameters param1 = new DynamicParameters();
                    //param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    //param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    //objDbConnectionHandler.ExecuteNonQuery("Sp_customerloan_bulk_upload", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    //strings = param1.Get<string>("OutputMessage").ToString();

                    //if (strings != "-1")
                    //{
                    //    string[] custDetails = strings.Split('^');
                    //    if (custDetails[1] == "1")
                    //    {
                            List<EnachBulkUploadProperties> bulkProperties = objDbConnectionHandler.GetRecords<EnachBulkUploadProperties>("select * from lms_los.TBL_ENACH_BULK_DTL where excel_id=" + id, DbConnectionHandler.SQLMode.Query, null);
                            response.DataList = bulkProperties;
                            response.status.code = APIStatus.success;
                            response.status.message = "Uploaded Successfully.Excel Id is " + id;
                            response.status.flag = ProcessStatus.success;
                }

                else
                {
                            response.status.code = APIStatus.exception;
                            response.status.message = "Failed";
                            response.status.flag = ProcessStatus.failed;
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
        public EnachDuplicationResponse EnachBulkDuplication(EnachDuplicationRequest request)
        {
            EnachDuplicationResponse Response = new EnachDuplicationResponse();
            List<string> _CMD = new List<string>();
            try
            {
                //string id = objDbConnectionHandler.GetRecord<string>("select t.mandate_id  from TBL_ENACH_PRESENTATION t  where to_char(sysdate, 'mm') = to_char(t.enter_date, 'mm') and t.mandate_id = '" + request.mandate + "'", DbConnectionHandler.SQLMode.Query, null);
                string id = "select t.mandate_id , t.enter_date first_submissiondate  from lms_los.TBL_ENACH_PRESENTATION t  where to_char(sysdate, 'mm') = to_char(t.enter_date, 'mm') and t.mandate_id = '" + request.mandate + "'";
                List<EnachDuplicationlist> List = objDbConnectionHandler.GetRecords<EnachDuplicationlist>(id, DbConnectionHandler.SQLMode.Query, null);
                //if (id == null)
                //{
                //    id = "0";
                //}
                // Response.mandate_id = id;
                Response.DataList = List;
                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;
                // }
                //    else
                //    {
                //    Response.status.code = APIStatus.no_Data_Found;
                //    Response.status.message = "No Data Found";
                //    Response.status.flag = ProcessStatus.success;
                //}






            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;

        }
        public EnachDuplicationinsertResponse EnachBulkDuplicationinsert(EnachDuplicationRequestinsert request)
        {
            EnachDuplicationinsertResponse response = new EnachDuplicationinsertResponse();
            List<string> _CMD = new List<string>();
            string paytype;
            try
            {
                for (int i = 0; i < request.EnachDuplica.Count(); i++)
                {
                    int cnt = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from lms_los.TBL_ENACH_PRESENTATION t where to_char(sysdate, 'mm') = to_char(t.enter_date, 'mm') and t.mandate_id = '" + request.EnachDuplica[i].mandate + "' and t.status_id = 0", DbConnectionHandler.SQLMode.Query, null);

                    if (cnt > 0)
                    {
                        _CMD.Add("update lms_los.TBL_ENACH_presentation set RESUBMISSION_DATE=sysdate,RESUBMISSION_BY='" + request.userid + "' where mandate_id = '" + request.EnachDuplica[i].mandate + "' and status_id = 0");
                    }
                    else
                    {
                        _CMD.Add("insert into lms_los.TBL_ENACH_presentation(mandate_id,installment_amount," +
                                "enter_by,enter_date,paymenttype,remarks,due_date,loan_id,status_id) values('" + request.EnachDuplica[i].mandate + "','" + request.EnachDuplica[i].amount + "'," +
                                "'" + request.userid + "',sysdate,'" + request.EnachDuplica[i].paymenttype + "','" + request.EnachDuplica[i].remarks + "','" + request.EnachDuplica[i].due_date + "','" + request.EnachDuplica[i].loan_id + "',0)");
                    }

                }


                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {


                    response.status.code = APIStatus.success;
                    response.status.message = "Successfully Updated";
                    response.status.flag = ProcessStatus.success;
                }

                else
                {
                    response.status.code = APIStatus.exception;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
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
        public EnachDuplicationReportResponse EnachBulkDuplicationReport(EnachDuplicationReportRequest request)
        {
            EnachDuplicationReportResponse response = new EnachDuplicationReportResponse();
            List<string> _CMD = new List<string>();
            try
            {
                string id = "select r.loan_no loan_id,pl.customer_id customer_ID,pl.customer_name,b.due_date,case paymenttype when 'Initial Enach presentation' then b.enter_date end first_submission_date,b.resubmission_date resubmission_date,case when b.resubmission_date is null" +
                    " then 'Initial Enach presentation' else 'Resubmission' end  resubmission_category from lms_los.tbl_enach_presentation b,lms_los.tbl_nach_registration  r," +
                    " pl_loan_master pl where b.mandate_id = r.mandate_id  and r.loan_no = pl.loan_id and to_date(b.enter_date) >= to_date('" + request.fromDate + "') and to_date(b.enter_date) <= to_date('" + request.toDate + "')";
                List<EnachBulkReportProperties> List = objDbConnectionHandler.GetRecords<EnachBulkReportProperties>(id, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    response.DataList = List;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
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
