using Dapper;
using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class DueDateChangeManager
    {
        public DueDateChangeResponse GetEMIDay(EMIDayGetRequest _EMIDayGetRequest)
        {
            DueDateChangeResponse dueDateChangeResponse = new DueDateChangeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                int emiday = objDbConnectionHandler.ExecuteScalar<int>("select to_char(entered_date,'DD') from pl_loan_master t where t.loan_id='" + _EMIDayGetRequest.Loan_ID + "' and t.product_id = " + _EMIDayGetRequest.Product_ID + " and t.firm_id = " + _EMIDayGetRequest.FIRM_ID + "", DbConnectionHandler.SQLMode.Query, null);
                if (emiday > 0)
                {
                    dueDateChangeResponse.EMI_DAY = emiday;
                    dueDateChangeResponse.status.code = APIStatus.success;
                    dueDateChangeResponse.status.message = "Success";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueDateChangeResponse.status.code = APIStatus.no_Data_Found;
                    dueDateChangeResponse.status.message = "No Data Found";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                //string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/getEMIDay", _EMIDayGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }


        public DueDateChangeGapDaysInterestResponse DueDateChangeGapDaysInterestDate(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysInterestResponse response = new DueDateChangeGapDaysInterestResponse();
            List<DueDateChangeGapDaysInterestProperties> properties = new List<DueDateChangeGapDaysInterestProperties>();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string query = string.Empty;
            try
            {
                query = "select to_char(duedate,'dd/MM/yyyy')  duedate  from table(lms_los.fn_duedatechangegapdates1('" + request.LOAN_ID + "'," + request.DUE_DAY + "))";
                properties = objDbConnectionHandler.GetRecords<DueDateChangeGapDaysInterestProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (properties.Count > 0)
                {
                    response.DateList = properties;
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
                response.status.message = "Internal Server Error";
               // string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDaysInterestDate", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }




        public DueDateChangeGetApprovalResponse DueDateChangeGetApproval(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    loan_id     " +
                        " ,product_id " +
                        " ,branch_id   " +
                        " ,customer_id   " +
                        " ,customer_name   " +
                        " ,to_char(loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,loan_amount   " +
                        " ,installment_paid   " +
                        " ,current_due   " +
                        " ,to_char(due_date,'dd/MM/yyyy')   due_date   " +
                        " ,due_day   " +
                        " ,gap_days_interest   " +
                        " ,to_char(next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,additional_charges   " +
                        " ,to_char(transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,treatment_details   " +
                        " ,GAP_DAYS_INTEREST_TREATMENT " +
                        " ,installment_amount   " +
                        " ,attachement   " +
                        " ,attachement_ext   " +
                        " ,attachement_type   " +
                        " ,attachementname   attachementName" +
                        " ,reason   " +
                        " ,comments   " +
                        " ,REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,REQUESTED_ON REQUESTED_ON   " +
                        " ,due_date_change_id " +
                        " ,document_id " +
                        " from lms_los.DUEDATECHANGE_REQUEST WHERE loan_id = '" + request.loan_id + "' and approved_by is null and status_id =2 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                //DueDateChangeDocumentProperties dueDateChangeDocument = new DueDateChangeDocumentProperties();


                if (loanDataList.Count() > 0)
                {
                    //    if (loanDataList[0].ATTACHEMENT == null)
                    //    {
                    //        dueDateChangeDocument = Get(loanDataList[0].document_id);
                    //        if (dueDateChangeDocument == null)
                    //        {
                    //            loanDataList[0].ATTACHEMENT = null;
                    //            loanDataList[0].attachement_Ext = null;
                    //        }
                    //        else
                    //        {
                    //            loanDataList[0].ATTACHEMENT = dueDateChangeDocument.Data;
                    //            loanDataList[0].attachement_Ext = dueDateChangeDocument.Extension;
                    //        }
                    //    }


                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change request found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                //string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGetApproval", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }



        public DueDateChangeGetApprovalResponse GetDueDateChangeCancelApproval(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    a.loan_id     " +
                        " ,a.product_id " +
                        " ,a.branch_id   " +
                        " ,a.customer_id   " +
                        " ,a.customer_name   " +
                        " ,to_char(a.loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,a.loan_amount   " +
                        " ,a.installment_paid   " +
                        " ,a.current_due   " +
                        " ,to_char(a.due_date,'dd/MM/yyyy')   due_date   " +
                        " ,a.due_day   " +
                        " ,a.gap_days_interest   " +
                        " ,to_char(a.next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,a.gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,a.additional_charges   " +
                        " ,to_char(a.transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(a.rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,a.treatment_details   " +
                        " ,a.GAP_DAYS_INTEREST_TREATMENT " +
                        " ,a.installment_amount   " +
                        " ,a.attachement   " +
                        " ,a.attachement_ext   " +
                        " ,a.attachement_type   " +
                        " ,a.attachementname   attachementName" +
                        " ,a.reason   " +
                        " ,a.comments   " +
                        " ,a.REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(a.REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,a.REQUESTED_ON REQUESTED_ON   " +
                        " ,a.due_date_change_id " +
                        " ,a.due_date_change_cancel_id " +
                        " ,a.document_id " +
                        " from lms_los.DUEDATECHANGE_CANCEL_REQUEST a, lms_los.DUEDATECHANGE_REQUEST b  WHERE a.loan_id = '" + request.loan_id + "' " +
                        " and a.due_date_change_id = b. due_date_change_id and a.loan_id =b.loan_id  and a.approved_by is  null and a.status_id =2 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                //DueDateChangeDocumentProperties dueDateChangeDocument = new DueDateChangeDocumentProperties();


                if (loanDataList.Count() > 0)
                {
                    //    if (loanDataList[0].ATTACHEMENT == null)
                    //    {
                    //        dueDateChangeDocument = GetCancelled(loanDataList[0].document_id);

                    //        if (dueDateChangeDocument == null)
                    //        {
                    //            loanDataList[0].ATTACHEMENT = null;
                    //            loanDataList[0].attachement_Ext = null;
                    //        }
                    //        else
                    //        {
                    //            loanDataList[0].ATTACHEMENT = dueDateChangeDocument.Data;
                    //            loanDataList[0].attachement_Ext = dueDateChangeDocument.Extension;
                    //        }
                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }



                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change cancel request found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/GetDueDateChangeCancelApproval", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }




        public DueDateChangeGetApprovalResponse GetDueDateChangeCancelRequest(DueDateChangeGetApprovalRequest request)
        {
            DueDateChangeGetApprovalResponse response = new DueDateChangeGetApprovalResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select    loan_id     " +
                        " ,product_id " +
                        " ,branch_id   " +
                        " ,customer_id   " +
                        " ,customer_name   " +
                        " ,to_char(loan_date,'dd/MM/yyyy')  loan_date  " +
                        " ,loan_amount   " +
                        " ,installment_paid   " +
                        " ,current_due   " +
                        " ,to_char(due_date,'dd/MM/yyyy')   due_date   " +
                        " ,due_day   " +
                        " ,gap_days_interest   " +
                        " ,to_char(next_due_date,'dd/MM/yyyy')   next_due_date" +
                        " ,gap_days_interest_amount  gap_days_interest_ampunt " +
                        " ,additional_charges   " +
                        " ,to_char(transaction_date,'dd/MM/yyyy')   transaction_date   " +
                        " ,to_char(rescheduling_effective_date,'dd/MM/yyyy')   rescheduling_effective_date   " +
                        " ,treatment_details   " +
                        " ,GAP_DAYS_INTEREST_TREATMENT " +
                        " ,installment_amount   " +
                        " ,attachement   " +
                        " ,attachement_ext   " +
                        " ,attachement_type   " +
                        " ,attachementname   attachementName" +
                        " ,reason   " +
                        " ,comments   " +
                        " ,REQUESTED_BY REQUESTED_BY   " +
                        " , fn_Get_UserDtl(REQUESTED_BY, 'EMPNAME') REQUESTED_NAME   " +
                        " ,REQUESTED_ON REQUESTED_ON   " +
                        " ,due_date_change_id " +
                        " ,document_id " +
                        " from lms_los.DUEDATECHANGE_REQUEST WHERE loan_id = '" + request.loan_id + "' and approved_by is not null and status_id =1 ";
                List<DueDateChangeGetApprovalProperties> loanDataList = objDbConnectionHandler.GetRecords<DueDateChangeGetApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);

               // DueDateChangeDocumentProperties dueDateChangeDocumentProperties = new DueDateChangeDocumentProperties();


                if (loanDataList.Count() > 0)
                {
                    //if (loanDataList[0].ATTACHEMENT == null)
                    //{
                    //    dueDateChangeDocumentProperties = Get(loanDataList[0].document_id);

                    //    if (dueDateChangeDocumentProperties == null)
                    //    {
                    //        loanDataList[0].ATTACHEMENT = null;
                    //        loanDataList[0].attachement_Ext = null;
                    //    }
                    //    else
                    //    {
                    //        loanDataList[0].ATTACHEMENT = dueDateChangeDocumentProperties.Data;
                    //        loanDataList[0].attachement_Ext = dueDateChangeDocumentProperties.Extension;
                    //    }
                    //}

                    response.DueDateChangeGetApprovalList = loanDataList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Due date change details found for the loan id";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
               // string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/GetDueDateChangeCancelRequest", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }



        public DueDateChangeGapDaysResponse DueDateChangeGapDaysInterest(DueDateChangeGapDaysRequest request)
        {
            DueDateChangeGapDaysResponse dueDateChangeResponse = new DueDateChangeGapDaysResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string data = objDbConnectionHandler.GetRecord<string>("select lms_los.fn_DueDateChangeGapDaysWithdt1('" + request.LOAN_ID + "'," + request.DUE_DAY + ", to_date('" + request.DUE_DATE + "','dd/MM/yyyy')) from dual", DbConnectionHandler.SQLMode.Query, null);
                if (data != null)
                {
                    string[] DueData = data.Split('|');
                    dueDateChangeResponse.Gap_Days_Interest = Convert.ToDecimal(DueData[0]);
                    dueDateChangeResponse.Next_Due_Date = Convert.ToDateTime(DueData[1]);
                    dueDateChangeResponse.Gap_Days = Convert.ToDecimal(DueData[2]);
                    dueDateChangeResponse.status.code = APIStatus.success;
                    dueDateChangeResponse.status.message = "Success";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    dueDateChangeResponse.status.code = APIStatus.no_Data_Found;
                    dueDateChangeResponse.status.message = "No Data Found";
                    dueDateChangeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                dueDateChangeResponse.status.flag = ProcessStatus.failed;
                dueDateChangeResponse.status.code = APIStatus.exception;
                dueDateChangeResponse.status.message = "Internal Server Error";
                //string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangeGapDaysInterest", request.ToString(), ex.Message.ToString(), null);

            }
            return dueDateChangeResponse;
        }



        public DueDateChangePostResponse DueDateChangePost(DueDateChangePostRequest request)
        {
            DueDateChangePostResponse response = new DueDateChangePostResponse();
            //  List<DueDateChangeDocumentProperties> documentList = new List<DueDateChangeDocumentProperties>();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string[] loanDetails = request.input_data.Split('^');
                if (loanDetails[0] == "1")
                {
                    string query = "select count(*) from  lms_los.DUEDATECHANGE_REQUEST t where  t.loan_id='" + request.loan_id + "' and STATUS_ID =2 ";
                    int app = objDbConnectionHandler.ExecuteScalar<int>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (app > 0)
                    {
                        response.outputMessage = "Success";
                        response.status.code = APIStatus.success;
                        response.status.message = "Already entered  Due Date Change Request,can you approve the same";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                }
                if (loanDetails[0] == "2" || loanDetails[0] == "3")
                {
                    string query = "select nvl(requested_by,'0') from  lms_los.DUEDATECHANGE_REQUEST where loan_id='" + request.loan_id + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.User_id)
                    {
                        response.status.code = APIStatus.success;
                        response.status.message = "Maker and Author should not be same";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                }
                if (loanDetails[0] == "5" || loanDetails[0] == "6")
                {
                    string query = "select nvl(requested_by,'0') from  lms_los.DUEDATECHANGE_CANCEL_REQUEST where loan_id='" + request.loan_id + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.User_id)
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Maker and Author should not be same";
                        response.status.flag = ProcessStatus.failed;
                        return response;
                    }
                }

                string strings = "";
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", request.firm_id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("BranchID", request.branch_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("PrdID", request.product_id, DbType.Int32, ParameterDirection.Input);
                param1.Add("InputData", request.input_data, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("UserID", request.User_id, DbType.String, ParameterDirection.Input, 1000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("lms_los.sp_duedate_change1", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                int result = 0;
                List<string> CMD = new List<string>();
                //    if (request.flag == 1)
                //    {
                //        if (loanDetails[0] == "1")
                //        {
                //            if (request.attachement != null)
                //            {
                //                dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                //                CMD.Add("update DUEDATECHANGE_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + request.attachement_Ext + "',ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' where loan_id ='" + request.loan_id + "'");
                //                dynamicParameterList[0] = dynamicParameters;
                //                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                //            }
                //        }
                //        if (loanDetails[0] == "4")
                //        {
                //            if (request.attachement != null)
                //            {
                //                dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                //                CMD.Add("update DUEDATECHANGE_CANCEL_REQUEST set ATTACHEMENT =:image ,ATTACHEMENT_EXT='" + request.attachement_Ext + "',ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' where loan_id ='" + request.loan_id + "'");
                //                dynamicParameterList[0] = dynamicParameters;
                //                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                //            }
                //        }
                //    }
                //    else if (request.flag == 0 && request.attachement != null && (loanDetails[0] == "1" || loanDetails[0] == "4"))
                //    {
                //        int documentNo = 0;

                //        DueDateChangeDocumentProperties document_dtl = new DueDateChangeDocumentProperties();
                //        GeneralDataManager generalDataManager = new GeneralDataManager();
                //        string application_id = objDbConnectionHandler.GetRecord<string>("select t.application_id from loan_master t where loan_id='" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                //        //int document = objDbConnectionHandler.GetRecord<int>("select nvl(max(document_id),0) from application_documents_dtl where application_id = " + application_id, DbConnectionHandler.SQLMode.Query, null);
                //        int Docflag = objDbConnectionHandler.ExecuteScalar<int>("select t.parmtr_value id from general_parameter t where t.parmtr_id=111", DbConnectionHandler.SQLMode.Query, null);
                //        if (loanDetails[0] == "1")
                //        {
                //            documentNo = int.Parse(request.product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 143, request.product_id));
                //            CMD.Add("update DUEDATECHANGE_REQUEST set ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + request.loan_id + "'");
                //            string query = generalDataManager.UpdateKeyValue(1, 0, 3, 143, request.product_id);
                //            CMD.Add(query);
                //        }
                //        else if (loanDetails[0] == "4")
                //        {
                //            documentNo = int.Parse(request.product_id.ToString() + generalDataManager.GetKeyValue(1, 0, 3, 145, request.product_id));
                //            CMD.Add("update DUEDATECHANGE_CANCEL_REQUEST set ATTACHEMENTNAME='" + request.attachementName + "' ,  ATTACHEMENT_TYPE ='" + request.attachement_type + "' , DOCUMENT_ID='" + documentNo + "' where loan_id ='" + request.loan_id + "'");
                //            string query = generalDataManager.UpdateKeyValue(1, 0, 3, 145, request.product_id);
                //            CMD.Add(query);
                //        }
                //        objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                //        document_dtl.ApplicationId = Convert.ToInt32(application_id);
                //        document_dtl.DocumentNo = documentNo;
                //        document_dtl.Extension = request.attachement_Ext;
                //        try
                //        {
                //            document_dtl.Data = Convert.FromBase64String(request.attachement);
                //        }
                //        catch (Exception ex)
                //        {
                //            response.status.code = APIStatus.invalidParameterValue;
                //            response.status.message = "Please provide a valid document format[should be base64] ";
                //            response.status.flag = ProcessStatus.success;
                //            return response;
                //        }
                //        documentList.Add(document_dtl);

                //        for (int k1 = 0; k1 < documentList.Count; k1++)
                //        {
                //            DueDateChangeDocumentProperties applicationDocumentMongo = documentList[k1];
                //            if (Docflag == 0)
                //            {
                //                UpdateDocuments(1, applicationDocumentMongo, loanDetails[0]);
                //            }

                //        }

                //    }
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    strings = custDetails[0];
                    string condition = custDetails[1];
                    if (condition == "0")
                    {
                        response.outputMessage = "Alert";
                        response.status.code = APIStatus.success;
                    }
                    if (condition == "1")
                    {
                        response.outputMessage = "Success";
                        response.status.code = APIStatus.success;
                    }
                    if (condition == "2")
                    {
                        response.outputMessage = "Failed";
                        response.status.code = APIStatus.failed;
                    }
                    response.status.message = strings;
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.outputMessage = "Failed";
                    response.status.code = APIStatus.exception;
                    response.status.message = strings;
                    response.status.flag = ProcessStatus.success;
                }



            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = "Internal Server Error";
                // string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/DueDateChangePost", request.ToString(), ex.Message.ToString(), null);

            }
            return response;
        }
        public SchemeidResponse Getscemeid(SchemeidRequest Request)
        {
            SchemeidResponse Response = new SchemeidResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                Response.schemalist = objDbConnectionHandler.GetRecords<SchemaroiProperties>("select t.scheme_id,t.interest_rate ROI from MANA0809.PL_LOAN_MASTER t where t.loan_id='"+Request.LOAN_ID+"'", DbConnectionHandler.SQLMode.Query, null);
                if (Response.schemalist.Count > 0)
                {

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
                Response.status.message = "Internal Server Error";
                //string errorcode = objDbConnectionHandler.InsertErrorLog("DueDateChange/getEMIDay", _EMIDayGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }

    }

}

   
