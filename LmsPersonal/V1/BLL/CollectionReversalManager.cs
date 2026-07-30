using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.BLL;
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
    public class CollectionReversalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public CollectionDResponse GetCollectionData(LoanDataRequest _loanDataRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CollectionDResponse collectionDResponse = new CollectionDResponse();

            //LoansNewManager loansManager = new LoansNewManager();
            try
            {
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from pl_loan_master l where l.loan_id = '" + _loanDataRequest.Loan_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                //string query = "select distinct t1.trans_id,t1.branch_id,t1.firm_id,t1.collection_amount, "+
                //               " t1.receipt_date,t1.RECEIPT_NUMBER ,t1.instrument_reference_no,p.payment_mode, "+
                //               " sm.account_name account_type "+
                //               " from loan_collection_master t1 left outer join subsidary_transaction s on t1.trans_id=s.trans_id "+
                //               " left outer join subsidary_master sm on s.account_no=sm.account_no ,loan_master t2,payment_mode p "+
                //               " where t1.loan_id = t2.loan_id and p.payment_mode_id=t1.instrument_id  and t1.status_id = 1 "+
                //               " and t2.loan_status = 1 and t1.collection_status in (1,2)  "+
                //               " and t1.loan_id = " + _loanDataRequest.Loan_ID + " and t1.firm_id = " + _loanDataRequest.FIRM_ID + " and t1.product_id = " + productid +
                //               "  and t1.trans_id not in (select cr.trans_id from loan_collection_reversal cr where cr.loan_id=t1.loan_id and cr.product_id=t1.product_id and cr.status in (2,1)) order by t1.receipt_date ";
                //string query = "select distinct t1.trans_id, " +
                //               " t1.branch_id, " +
                //               " t1.firm_id, " +
                //               " t1.collection_amount, " +
                //               " t1.receipt_date, " +
                //               " t1.RECEIPT_NUMBER, " +
                //               " t1.instrument_reference_no, " +
                //               " p.payment_mode, " +
                //               " sm.account_name account_type " +
                //               " from mana0809.pl_loan_master t2 , lms_los.pl_loan_collection_master t1 " +
                //               " left outer join lms_los.payment_mode p " +
                //               " on    p.payment_mode_id = t1.instrument_id " +
                //               " and p.product_id = t1.product_id " +
                //               " and p.firm_id = t1.firm_id " +
                //               " left outer join subsidary_master sm " +
                //               " on    p.ledger_id = sm.PARENT_ACC " +
                //               //" and t1.subaccount_no = sm.ACCOUNT_NO " +
                //               " and t1.firm_id = sm.FIRM_ID " +
                //               " and t1.branch_id = sm.BRANCH_ID " +
                //               " left outer join subsidary_transaction s on t1.trans_id = s.trans_id " +
                //               " where t1.loan_id = t2.loan_id " +
                //               //" and t1.status_id = 1 " +
                //               " and t2.loan_status = 1 " +
                //               " and t1.collection_status in (1, 2) " +
                //               " and t1.loan_id ='" + _loanDataRequest.Loan_ID +
                //               "'and t1.firm_id =" + _loanDataRequest.FIRM_ID +
                //               " and t1.product_id =" + _loanDataRequest.Product_ID +
                //               " and t1.trans_id not in (select cr.trans_id " +
                //               " from lms_los.loan_collection_reversal cr " +
                //               " where cr.loan_id = t1.loan_id " +
                //               " and cr.product_id = t1.product_id " +
                //               " and cr.status in (2, 1)) " +
                //               " order by t1.receipt_date "; //latest
                //string query = "select distinct t1.trans_id,t1.branch_id,t1.firm_id,t1.collection_amount,t1.receipt_date,t1.RECEIPT_NUMBER ,t1.instrument_reference_no,p.payment_mode,  sm.account_name account_type from loan_collection_master t1 left outer join subsidary_transaction s on t1.trans_id=s.trans_id left outer join subsidary_master sm on s.account_no=sm.account_no ,loan_master t2,payment_mode p  where t1.loan_id = t2.loan_id and p.payment_mode_id=t1.instrument_id  and t1.status_id = 1 and t2.loan_status = 1 and t1.collection_status in (1,2) and t1.collection_status <> 1 and t1.loan_id = " + _loanDataRequest.Loan_ID + " and t1.firm_id = " + _loanDataRequest.FIRM_ID + " and t1.product_id = " + _loanDataRequest.Product_ID + " and t1.branch_id = " + _loanDataRequest.BRANCH_ID + "";
                string query = "select distinct t1.trans_id,t1.branch_id,t1.firm_id,t1.collection_amount,t1.receipt_date,t1.RECEIPT_NUMBER, " +
                              "  '', case t1.mode_of_collection  when 1 then 'CASH' when 2 then 'ENACH' when 99 then 'PAYU' " +
                              " else null  end paymode, case t1.mode_of_collection when 1 then 'CASH' when 2 then " +
                              " 'ENACH' when 99 then  'PAYU' else null end  account_type from mana0809.pl_loan_master t2, lms_los.pl_loan_collection_master t1 " +
                              " where t2.loan_id = t1.loan_id and t1.loan_id='"+ _loanDataRequest.Loan_ID +"' and t2.loan_status = 1 order by t1.receipt_date ";

                List<CollectionDProperties> collList = objDbConnectionHandler.GetRecords<CollectionDProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (collList.Count() > 0) 
                {
                    collectionDResponse.collDataList = collList;
                    collectionDResponse.status.code = APIStatus.success;
                    collectionDResponse.status.message = "Success";
                    collectionDResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    collectionDResponse.status.code = APIStatus.no_Data_Found;
                    collectionDResponse.status.message = "No Data Found";
                    collectionDResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                collectionDResponse.status.flag = ProcessStatus.failed;
                collectionDResponse.status.code = APIStatus.exception;
                collectionDResponse.status.message = "Internal Server Error";
               // string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversal/getCollectionData", _loanDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionDResponse;
        }


        public CollectionReversalResponse CollectionReversalRequest(CollectionReversalRequest _collectionReversalRequest)
        {
            CollectionReversalResponse collectionReversalResponse = new CollectionReversalResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from mana0809.pl_loan_master l where l.loan_id = '" + _collectionReversalRequest.LOAN_ID + "'", DbConnectionHandler.SQLMode.Query, null);
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _collectionReversalRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchId", _collectionReversalRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ProductID", productid, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanId", _collectionReversalRequest.LOAN_ID, DbType.String, ParameterDirection.Input, 30);
                param1.Add("TransId", _collectionReversalRequest.TRANS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("TransDt", _collectionReversalRequest.TRANS_DATE, DbType.DateTime, ParameterDirection.Input);
                param1.Add("TransAmt", _collectionReversalRequest.TRANS_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("EnteredBy", _collectionReversalRequest.ENTERED_BY, DbType.String, ParameterDirection.Input, 200);
                param1.Add("Remark_id", _collectionReversalRequest.REMARKS_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("remark_Text", _collectionReversalRequest.REMARKS_TEXT, DbType.String, ParameterDirection.Input, 500);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                objDbConnectionHandler.ExecuteNonQuery("sp_loan_coll_Reversal_Request", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                collectionReversalResponse.outputMessage = strings;
                collectionReversalResponse.status.code = APIStatus.success;
                collectionReversalResponse.status.message = "Success";
                collectionReversalResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                collectionReversalResponse.status.flag = ProcessStatus.failed;
                collectionReversalResponse.status.code = APIStatus.exception;
                collectionReversalResponse.status.message = "Internal Server Error";
              //  string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversal", _collectionReversalRequest.ToString(), ex.Message.ToString(), null);

            }
            return collectionReversalResponse;
        }
        public CollectionReversalDocUploadResponse upload(collectionReversalDocUploadRequest Request)
        {
            CollectionReversalDocUploadResponse response = new CollectionReversalDocUploadResponse();
            List<string> CMD = new List<string>();
            List<string> CMD1 = new List<string>();
            DynamicParameters dynamicParameters1 = new DynamicParameters();
            DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
            byte[] Data = null;
            string query = "select count(*) from lms_los.tbl_collreversal_document t where t.loan_id='" + Request.loan_id + "' and t.trans_id='" + Request.trans_id + "'";
            int Count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
            if (Count > 0)
            {


                response.status.message = "Already Added!";

            }
            else
            {
                if (!string.IsNullOrEmpty(Request.attachment) )
                {
                    CMD.Add("insert into lms_los.tbl_collreversal_document(loan_id,trans_id,USERID,ATTACHEMENTNAME,ATTACHEMENT_EXT,ATTACHEMENT_TYPE,REQUESTED_NAME)values('" + Request.loan_id+"','"+Request.trans_id+"','"+Request.USERID+"','"+Request.ATTACHEMENTNAME+"','"+Request.ATTACHEMENT_EXT+"','"+Request.ATTACHEMENT_TYPE+"','"+Request.REQUESTED_NAME+"')");
                    try
                    {
                        Data = Convert.FromBase64String(Request.attachment);
                        dynamicParameters1.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                        //Data1 = Convert.FromBase64String(request.legalCertificate);
                       // dynamicParameters1.Add("data1", Data1, DbType.Binary, ParameterDirection.Input);





                    }
                    catch (Exception e)
                    {
                        response.status.code = APIStatus.invalidParameterValue;
                        response.status.message = "Please provide a valid document";
                        response.status.flag = ProcessStatus.success;
                        return response;
                    }
                    CMD1.Add("update lms_los.tbl_collreversal_document set  attachment=:data  where loan_id='" + Request.loan_id + "' and trans_id='"+Request.trans_id+"'");
                   // CMD1.Add("update lms_los.tbl_loan_accountstatus set  legalCertificate=:data1 where loanId='" + request.loanId + "'");
                   dynamicParameterList2[0] = dynamicParameters1;
                   // dynamicParameterList2[1] = dynamicParameters1;
                    int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                    if (result > 0)
                    {


                        int result2 = objDbConnectionHandler.ExecuteNonQuery(CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                        //int result2 = dbConnectionHandler.ExecuteNonQuery(null,upParam);
                        if (result2 > 0)
                        {
                            response.status.code = APIStatus.success;
                            response.status.message = "Success";
                            response.Message = "Success";
                            response.status.flag = ProcessStatus.success;
                        }
                        else
                        {


                            response.status.code = APIStatus.failed;
                            response.status.message = "failed to upload";
                            response.Message = "failed";
                            response.status.flag = ProcessStatus.failed;
                        }

                    }
                    else
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.Message = "Failed";
                        response.status.flag = ProcessStatus.failed;
                    }
                }




                else
                {

                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.Message = "Please Provide the documents for upload";
                    response.status.flag = ProcessStatus.failed;

                }

            }
            return response;

        }
        public GetCollectionReversalDocUploadResponse GetCollectionReversalDocument(GetcollectionReversalDocUploadRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();

            GetCollectionReversalDocUploadResponse Response = new GetCollectionReversalDocUploadResponse();

            //LoansNewManager loansManager = new LoansNewManager();
            try
            {
                string query = "select *  from lms_los.tbl_collreversal_document t where t.loan_id='"+Request.loan_id+"' and t.trans_id='"+Request.trans_id+"'";

                Response.SettlementList = objDbConnectionHandler.GetRecords<dataProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (Response.SettlementList.Count>0)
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
                // string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversal/getCollectionData", _loanDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return Response;
        }

    }
}
