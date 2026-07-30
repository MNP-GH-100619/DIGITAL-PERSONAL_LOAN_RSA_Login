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
namespace LMSAPI.V1.BLL
{
    public class InstrumentRealisationManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            
        public InstrumentRealisationResponse GetPendingClearanceList(PendingClearanceRequest _pendingClearanceRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            LoansManager loansManager = new LoansManager();
            InstrumentRealisationResponse instrumentRealisationResponse = new InstrumentRealisationResponse();
            try
            {
                List<PendingClearanceProperties> pendingClearanceList = loansManager.GetPendingClearanceList(_pendingClearanceRequest).pendingClearanceList;
              

                if (pendingClearanceList.Count() > 0)
                {
                    instrumentRealisationResponse.pendingClearanceList = pendingClearanceList;
                    instrumentRealisationResponse.status.code = APIStatus.success;
                    instrumentRealisationResponse.status.message = "Success";
                    instrumentRealisationResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instrumentRealisationResponse.status.code = APIStatus.no_Data_Found;
                    instrumentRealisationResponse.status.message = "No Data Found";
                    instrumentRealisationResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                instrumentRealisationResponse.status.flag = ProcessStatus.failed;
                instrumentRealisationResponse.status.code = APIStatus.exception;
                instrumentRealisationResponse.status.message = ex.Message;
            }
            return instrumentRealisationResponse;
        }     
        public InstrumentRealisationResponse AddInstrumentRealisation(InstrumentRealisationRequest _instrumentRealisationRequest)
        {
            InstrumentRealisationResponse instrumentRealisationResponse = new InstrumentRealisationResponse();
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();               
                param1.Add("FirmID", _instrumentRealisationRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _instrumentRealisationRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _instrumentRealisationRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanDetails", _instrumentRealisationRequest.LOAN_DETAILS, DbType.String, ParameterDirection.Input, 2000);
                param1.Add("UserID", _instrumentRealisationRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output,4000);
                objDbConnectionHandler.ExecuteNonQuery("lms_los.Sp_Loan_Realization", DbConnectionHandler.SQLMode.StoredProcedure, param1);           
                strings = param1.Get<string>("OutputMessage").ToString();
                instrumentRealisationResponse.outputMessage = strings;
                instrumentRealisationResponse.status.code = APIStatus.success;
                instrumentRealisationResponse.status.message = "Success";
                instrumentRealisationResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                instrumentRealisationResponse.status.flag = ProcessStatus.failed;
                instrumentRealisationResponse.status.code = APIStatus.exception;
                instrumentRealisationResponse.status.message = ex.Message;
            }
            return instrumentRealisationResponse;
        }
       public BulkRealisationResponse BulkInstrumentRealisation(InstrumentBulkRealisationRequest request)
        {
            BulkRealisationResponse response = new BulkRealisationResponse();
            //1#63#16-12-2019#618~811~86^
            //c/b#instrumentId#instrumentdate#loanId~collectionId~collectionAmount^
            try
            {

                List<string> _CMD = new List<string>();
                _CMD.Clear();
                int type;
                int id = objDbConnectionHandler.ExecuteScalar<int>("select value from key_master where key_id = 123 and firm_id = 0 and branch_id = 0 and module_id = 3", DbConnectionHandler.SQLMode.Query, null);
                _CMD.Add("insert into tbl_bulk_realisation_master(EXCEL_ID,	FIRM_ID	,BRANCH_ID	,ENTER_BY,	ENTER_DATE)values("+ id + ","+ request.FIRM_ID + ","+ request.BRANCH_ID + ",'"+ request.USER_ID + "',sysdate)");
                for (int i = 0; i < request.realisationRequest.Count(); i++)
                {
                    if(request.realisationRequest[i].collectionType == "C")
                    {
                        type = 1;
                    }
                    else
                    {
                        type = 2;
                    }
                    string loanDtls = type + "#" + request.paymentId + "#" + Convert.ToDateTime(request.realisationRequest[i].instrumentDt).ToString("dd/MM/yyyy") + "#" + request.realisationRequest[i].loanId + "~" + request.realisationRequest[i].collectionId + "~" + request.realisationRequest[i].collectionAmt + "~"+ request.realisationRequest[i].reasonCode+ "^";

                    _CMD.Add("insert into tbl_bulk_realisation_dtl( EXCEL_ID,	CUST_ID	,LOAN_ID,	COLLECTION_AMT,	COLLECTION_ID,	LOAN_DTL,	EFFECTIVE_DATE,	RECEIPTNO,	PAYMENTMODE,	REMARKS,	STATUS_ID,	REASON_CODE,	EXCEPTION_REMARKS	,instrument_reference_no, receipt_purpose,bounce_cancel_date,deposit_bank_acc ) " +
                        "values(" + id + ",'" + request.realisationRequest[i].custId + "','" + request.realisationRequest[i].loanId + "'," + request.realisationRequest[i].collectionAmt + "," + request.realisationRequest[i].collectionId + ",'" + loanDtls + "','" + Convert.ToDateTime(request.realisationRequest[i].effectiveDt).ToString("dd/MMM/yyyy") + "','" + request.realisationRequest[i].receiptNo + "','" + request.paymentId + "','" + request.realisationRequest[i].remarks + "',0,'" + request.realisationRequest[i].reasonCode + "','','"+ request.realisationRequest[i].instruRefNo + "','"+ request.realisationRequest[i].receiptPurpose + "','"+ Convert.ToDateTime(request.realisationRequest[i].bounceCancelDt).ToString("dd/MMM/yyyy") + "','"+ request.realisationRequest[i].depositBankAcc + "')");


                }
                _CMD.Add("update key_master set value=value+1 where key_id = 123 and firm_id = 0 and branch_id = 0 and module_id = 3");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    string strings;
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("ID", id, DbType.Int32, ParameterDirection.Input, 14);
                    param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                    objDbConnectionHandler.ExecuteNonQuery("sp_realisation_bulk", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("OutputMessage").ToString();

                    if (strings != "-1")
                    {
                        string[] custDetails = strings.Split('^');
                        if (custDetails[1] == "1")
                        {
                          //  List<BulkRealisationProperties> bulkPropoerties = objDbConnectionHandler.GetRecords<BulkRealisationProperties>("select m.EXCEL_ID,m.FIRM_ID,m.BRANCH_ID, a.CUST_ID, a.LOAN_ID,      a.COLLECTION_AMT,   a.COLLECTION_ID,  a.LOAN_DTL, a.EFFECTIVE_DATE,  a.RECEIPTNO,  a.PAYMENTMODE,  a.REMARKS, a.STATUS_ID,  t.REASON_NAME,    a.EXCEPTION_REMARKS from TBL_BULK_REALISATION_MASTER m,tbl_bulk_realisation_dtl a left outer join  reason_master t on  t.REASON_CODE =a.REASON_CODE where m.EXCEL_ID = " + id + " and a.EXCEL_ID=m.EXCEL_ID "
                             List < BulkRealisationProperties > bulkPropoerties = objDbConnectionHandler.GetRecords<BulkRealisationProperties>("select m.EXCEL_ID,  m.FIRM_ID,   m.BRANCH_ID, a.CUST_ID,  a.LOAN_ID,      a.COLLECTION_AMT,   a.COLLECTION_ID,      a.LOAN_DTL,a.EFFECTIVE_DATE,   a.RECEIPTNO,     p.payment_mode PAYMENTMODE,   a.REMARKS,     a.STATUS_ID,   t.REASON_NAME,    t.reason_code,   a.instrument_reference_no,   a.EXCEPTION_REMARKS, m.enter_by from TBL_BULK_REALISATION_MASTER m, payment_mode p ,tbl_bulk_realisation_dtl a left outer join reason_master t on t.REASON_CODE = a.REASON_CODE where m.EXCEL_ID = " + id + "  and a.EXCEL_ID = m.EXCEL_ID  and p.payment_mode_id = a.paymentmode", DbConnectionHandler.SQLMode.Query, null);

                            response.BulkRealisations = bulkPropoerties;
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
