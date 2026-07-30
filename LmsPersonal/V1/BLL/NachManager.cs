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

namespace LmsPersonal.V1.BLL
{
    public class NachManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public InstallmentResponse GetInstallmentDtl(InstallmentRequest installmentRequest)
        {
            InstallmentResponse response = new InstallmentResponse();
            InstallmentResponse installResponse = new InstallmentResponse();
            List<string> cmd = new List<string>();
            string query;
            try
            {
                string dueDt = Convert.ToDateTime(installmentRequest.getDate).ToString("dd/MMM/yyyy");
                //query = "select t.*, a.MANDATE_id MANDATE_code, l.CUSTOMER_ID, l.CUSTOMER_NAME from pl_loan_installment_dtl t, lms_los.tbl_nach_registration a,lms_los.TBL_NACH_REGISTRATION_DTL l, pl_loan_master m where t.loan_id = a.loan_no and a.mandate_code=l.mandate_code and t.loan_id=m.loan_id and t.status = 0 and   a.status_id in (0,1,2,3,4) and m.loan_status <> 0 and t.DUE_DATE = to_date('" + installmentRequest.getDate + "', 'MM-dd-yyyy HH:MI:SS AM')    and t.loan_id NOT IN (select n.loan_id from lms_los.tbl_nach_realisation n where n.due_date = to_date('" + installmentRequest.getDate + "', 'MM-dd-yyyy HH:MI:SS AM'))";
                //query = "select t.*, a.MANDATE_id MANDATE_code, l.CUSTOMER_ID, l.CUSTOMER_NAME from pl_loan_installment_dtl t, lms_los.tbl_nach_registration a,lms_los.TBL_NACH_REGISTRATION_DTL l, pl_loan_master m where t.loan_id = a.loan_no and a.mandate_code=l.mandate_code and t.loan_id=m.loan_id  and a.status_id in (0,1,2,3,4) and m.loan_status <> 0 and t.DUE_DATE = to_date('" + installmentRequest.getDate + "', 'MM-dd-yyyy HH:MI:SS AM')    and t.loan_id NOT IN (select n.loan_id from lms_los.tbl_nach_realisation n where n.due_date = to_date('" + installmentRequest.getDate + "', 'MM-dd-yyyy HH:MI:SS AM'))";//latest
                query = "select t.*, a.MANDATE_id MANDATE_code, l.CUSTOMER_ID, l.CUSTOMER_NAME from pl_loan_installment_dtl t, lms_los.tbl_nach_registration a,lms_los.TBL_NACH_REGISTRATION_DTL l, pl_loan_master m where t.loan_id = a.loan_no and a.mandate_code=l.mandate_code and t.loan_id=m.loan_id  and a.status_id in (0,1,2,3,4) and m.loan_status <> 0 and t.DUE_DATE = to_date('" + dueDt + "')    and t.loan_id NOT IN (select n.loan_id from lms_los.tbl_nach_realisation n where n.due_date = to_date('" + dueDt + "'))";
                installResponse.instaProperties = dbConnectionHandler.GetRecords<InstallmentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (installResponse.instaProperties.Count > 0)
                {
                    response.instaProperties = installResponse.instaProperties;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                return response;
            }
        }

        //-------------------------------------Create ach debit-----------------------------------
        public ACHDebitResponse createACHDebit(CreateACHDebitRequest request)
        {
            //ACHDebitResponse response = new ACHDebitResponse();
            ACHDebitResponse achDebitResponse = new ACHDebitResponse();

            //if (ACHDebitValidationUtil.CreateACHDebitValidations(response, request))
            //{
                ApiManager apiManager = new ApiManager();
                string url = $"v1/ach_debits";
                try
                {
                    var tuple = apiManager.InvokePostHttpClient<ACHDebitResponse, CreateACHDebitRequest>(request, url);
                    achDebitResponse = tuple.Item1;
                    if (achDebitResponse.id != null)
                    {
                        //response.Data = achDebitResponse;
                        achDebitResponse.status.code = APIStatus.success;
                        achDebitResponse.status.message = "Success";
                        achDebitResponse.status.flag = ProcessStatus.success;
                        return achDebitResponse;
                    }
                    else
                    {
                        achDebitResponse.status.code = APIStatus.no_Data_Found;
                        achDebitResponse.status.message = "No Data Found";
                        achDebitResponse.status.flag = ProcessStatus.success;
                        return achDebitResponse;
                    }
                }
                catch (Exception ex)
                {
                    Exception exception = ex;
                    achDebitResponse.status.flag = ProcessStatus.failed;
                    achDebitResponse.status.code = APIStatus.exception;
                    achDebitResponse.status.message = ex.Message;
                    return achDebitResponse;
                }
            }

        //------------------------------------------get payment mode--------------------------------
        public PaymentModeResponses GetPaymentModes(int flag, GeneralRequests _generalRequest)
        {
            PaymentModeResponses paymentModeResponse = new PaymentModeResponses();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from lms_los.pl_payment_mode t1 where t1.status_id in(1,2) and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else if (flag == 2)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from lms_los.pl_payment_mode t1 where t1.status_id=2 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + "and t1.CLEARANCE_METHOD=1 order by t1.PAYMENT_MODE";

                }
                else
                {
                    query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from lms_los.pl_payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";


                }
            
                // query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";
                GenManager generalManager = new GenManager();
                CommonMasterRequests commonMasterRequest = new CommonMasterRequests();
                commonMasterRequest = new CommonMasterRequests();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperty> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                LoanManager loansManager = new LoanManager();
                FirmRequests firmRequest = new FirmRequests();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<AccountSearchProperty> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<PaymentModeProperty> payModeList = dbConnectionHandler.GetRecords<PaymentModeProperty>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payModeList.Count() > 0 || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    paymentModeResponse.statusList = statusList;
                    paymentModeResponse.accountNoList = accountList;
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
        //--------------------------Add Inst Collection------------------------------------------------------------------
        public CollectionResponse AddInstCollection(CollectionRequest _collectionRequest)
        {
            CollectionResponse collectionResponse = new CollectionResponse();
           // Response<CollectionResponse> response = new Response<CollectionResponse>();
            List<string> cmd = new List<string>();
            dbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", _collectionRequest.CUST_ID, DbType.String, ParameterDirection.Input, 14);
                param1.Add("LoanId", _collectionRequest.LOAN_ID, DbType.String, ParameterDirection.Input);
                param1.Add("CollectionAmt", _collectionRequest.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("PaymentDtls", _collectionRequest.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                dbConnectionHandler.ExecuteNonQuery("Sp_pl_eloan_CollectionDtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                cmd.Add("insert into lms_los.tbl_pl_nach_realisation select t.*,to_date('" + _collectionRequest.presented_date + "','MM-dd-yyyy HH:MI:SS AM'),'" + _collectionRequest.presented_id + "',0,'','" + _collectionRequest.enter_by + "',sysdate,'','','" + _collectionRequest.sponser_bank + "','" + _collectionRequest.utility_code + "' from pl_loan_installment_dtl t where t.loan_id='" + _collectionRequest.LOAN_ID + "' and due_date= to_date('" + _collectionRequest.due_date + "','MM-dd-yyyy HH:MI:SS AM')");
                dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (strings != "-1")
                {
                    string[] custDetails = strings.Split('^');
                    if (custDetails[1] == "1")
                    {
                        collectionResponse.outputMessage = strings;
                        collectionResponse.status.code = APIStatus.success;
                        collectionResponse.status.message = "Success";
                        collectionResponse.status.flag = ProcessStatus.success;
                        
                    }
                    else
                    {

                        collectionResponse.status.code = APIStatus.no_Data_Found;
                        collectionResponse.status.message = "No Data Found";
                        collectionResponse.status.flag = ProcessStatus.success;

                    }
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                collectionResponse.status.flag = ProcessStatus.failed;
                collectionResponse.status.code = APIStatus.exception;
                collectionResponse.status.message = ex.Message;
            }
            return collectionResponse;
        }

        //**************************************check bounce*******************************************************
        //-------------------------------------get loan data---------------------------------------------------------------
        public InstCollectionResponses GetLoanData(LoanSearchRequests _loanSearchRequest, GeneralRequests _generalRequest)
        {
            dbConnectionHandler = new DbConnectionHandler();

            InstCollectionResponses instCollectionResponse = new InstCollectionResponses();

            LoanManager loansManager = new LoanManager();
            if (_loanSearchRequest.SEARCH_TYPE == string.Empty || _loanSearchRequest.SEARCH_DATA == string.Empty)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.invalidParameterValue;
                instCollectionResponse.status.message = "Please enter search type and search data";
                return instCollectionResponse;
            }
            try
            {
                List<LoanSearchProperty> loanDataList = loansManager.GetLoanData(_loanSearchRequest).loanDataList;

                List<PaymentModeProperty> paymentmodeList = loansManager.GetPaymentModes(_generalRequest, 1).paymentModeList;


                SubAccountSearchRequests subAccountSearchRequest = new SubAccountSearchRequests();
                List<SubAccountSearchProperty> subaccountList = loansManager.GetSubAccountList(subAccountSearchRequest).accountList;



                if (paymentmodeList.Count() > 0 && loanDataList != null)
                {
                    instCollectionResponse.loanDataList = loanDataList;
                    instCollectionResponse.paymentModeList = paymentmodeList;
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.status.code = APIStatus.no_Data_Found;
                    instCollectionResponse.status.message = "No Data Found";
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

        //-----------------------------------instrument realization--------------------------------------------
        public InstrumentRealisationResponses AddInstrumentRealisation(InstrumentRealisationRequests _instrumentRealisationRequest)
        {
            InstrumentRealisationResponses instrumentRealisationResponse = new InstrumentRealisationResponses();
            dbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("FirmID", _instrumentRealisationRequest.FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("BranchID", _instrumentRealisationRequest.BRANCH_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("ModuleID", _instrumentRealisationRequest.MODULE_ID, DbType.Int32, ParameterDirection.Input, 4);
                param1.Add("LoanDetails", _instrumentRealisationRequest.LOAN_DETAILS, DbType.String, ParameterDirection.Input, 2000);
                param1.Add("UserID", _instrumentRealisationRequest.USER_ID, DbType.String, ParameterDirection.Input, 200);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);
                dbConnectionHandler.ExecuteNonQuery("Sp_Loan_Realization", DbConnectionHandler.SQLMode.StoredProcedure, param1);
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
        public NACHResendResponse NACHResend(NachresendRequest nachresendRequest)
        {
            NACHResendResponse Response = new NACHResendResponse();
            dbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("CustId", nachresendRequest.CUST_ID, DbType.String, ParameterDirection.Input, 14);
                param1.Add("LoanAmt", nachresendRequest.LOAN_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("SchemeID", nachresendRequest.SCHEME_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("InterestRate", nachresendRequest.INTEREST_RATE, DbType.Decimal, ParameterDirection.Input);
                param1.Add("SchemeDtls", nachresendRequest.SCHEME_DTLS, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("PaymentDtls", nachresendRequest.PAYMENT_DTL, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("TypeId", nachresendRequest.TYPE_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                dbConnectionHandler.ExecuteNonQuery("Sp_pl_enach", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {
                    Response.outputMessage = strings;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success!";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.outputMessage = strings;
                    Response.status.code = APIStatus.exception;
                    Response.status.message = "Failed!";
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

        //-----------------------------------------------MandateID
        public GetMandateIDResponse GetMandateId(GetMandateIDRequest Request)
        {
            GetMandateIDResponse response = new GetMandateIDResponse();
            GetMandateIDResponse mandResponse = new GetMandateIDResponse();
            List<string> cmd = new List<string>();
            string query;
            try
            {
                query = "select t.mandate_id MandateId from lms_los.tbl_nach_registration t where t.loan_no='"+ Request.LoanNo +"'";
                mandResponse.mandateList= dbConnectionHandler.GetRecords<GetMandateIDProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (mandResponse.mandateList.Count > 0)
                {
                    response.mandateList = mandResponse.mandateList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
            }
            catch (Exception ex)
            {
                Exception exception = ex;
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                return response;
            }
        }

    }
}

