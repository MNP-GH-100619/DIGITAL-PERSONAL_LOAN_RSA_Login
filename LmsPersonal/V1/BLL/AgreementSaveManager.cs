using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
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
   
    public class AgreementSaveManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public AgreementSaveResponse SaveAgreement(AgreementSaveRequest request)
        {
            AgreementSaveResponse response = new AgreementSaveResponse();
          
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("insert into  pl_loan_agreements(loan_id,document_id,agreement_date,ip_address,status_id,agreement_type) values(" + request.loanId + ",'" + request.documentId + "',sysdate,'" + request.ip_address + "',0,'" + request.agreementType + "')");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Insertion Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }


        public EsignDocSaveResponse GetDetails(GetAllDocumentDetails request)
        {
            EsignDocSaveResponse response = new EsignDocSaveResponse();

            try
            {

                List<EsignDocSaveProperties> result = objDbConnectionHandler.GetRecords<EsignDocSaveProperties>("select t.* from PL_LOAN_AGREEMENTS t where t.loan_id='" + request.loanId + "' and t.status_id=0", DbConnectionHandler.SQLMode.Query, null).ToList();
                if (result.Count > 0)
                {
                    response.resultset = result;
                    response.status.code = APIStatus.success;
                    response.status.message = "success";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;

                }

                return response;
            }
            catch (Exception ex)
            {

                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
                return response;
            }

        }

        public EsignDocSaveResponse GetAllDetails()
        {
            EsignDocSaveResponse response = new EsignDocSaveResponse();

            try
            {

                List<EsignDocSaveProperties> result = objDbConnectionHandler.GetRecords<EsignDocSaveProperties>("select t.* from PL_LOAN_AGREEMENTS t where t.status_id=0 and t.agreement_type='E'", DbConnectionHandler.SQLMode.Query, null).ToList();
                if (result.Count > 0)
                {
                    response.resultset = result;
                    response.status.code = APIStatus.success;
                    response.status.message = "success";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;

                }

                return response;
            }
            catch (Exception ex)
            {

                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
                return response;
            }

        }




        public getLanguageDetailsResponse getLanguageDetails()
        {
            getLanguageDetailsResponse response = new getLanguageDetailsResponse();

            try
            {

                List<getlanguageDetails> result = objDbConnectionHandler.GetRecords<getlanguageDetails>("select t.language_id,t.language_name,t.mobile_no from tbl_languagedtl t where t.STATUS_ID<>0", DbConnectionHandler.SQLMode.Query, null).ToList();
                if (result.Count > 0)
                {
                    response.resultset = result;
                    response.status.code = APIStatus.success;
                    response.status.message = "success";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.success;

                }

                return response;
            }
            catch (Exception ex)
            {

                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
                return response;
            }

        }


        public getLoanTenureResponse getTenure(LoanIdrequest request)
        {
            getLoanTenureResponse Response = new getLoanTenureResponse();
            try
            {
                int tenure = objDbConnectionHandler.GetRecord<int>("select a.tenure from pl_loan_agreements p,(select t.loan_id,max(t.to_tenure) tenure from pl_installment_dtl t group by t.loan_id) a where p.loan_id=a.loan_id and p.loan_id='"+request.loanID+"'", DbConnectionHandler.SQLMode.Query, null);
                if(tenure>0)
                {
                    Response.tenure= tenure;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "success";
                    Response.status.flag = ProcessStatus.success;

                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                return Response;
            }
            catch(Exception ex)
            {
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
                return Response;
            }
        }



        public EsignDocSaveResponse Update(GetDocumentDetails request)
        {
            EsignDocSaveResponse response = new EsignDocSaveResponse();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("update  pl_loan_agreements t set t.status_id=1 where t.document_id='" + request.documentID + "'");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Updation Failed";
                    response.status.flag = ProcessStatus.failed;
                }

                return response;
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
                return response;
            }
        }


        public getLoanDetailsRespose getLoanDtl(getLoanIdDetails request)
        {
            getLoanDetailsRespose Response = new getLoanDetailsRespose();
            List<getLoanIdDetailsProp> _prop = new List<getLoanIdDetailsProp>();
            try
            {
             _prop = objDbConnectionHandler.GetRecords<getLoanIdDetailsProp>("select  t.loan_id,t.interest_rate,t.loan_amount,t.tenure,t.customer_name," +
                 "t.customer_id,t.firm_id,t.loan_date,t.scheme_id,p.ip_address,c.phone2 mob,p.document_id docId from pl_loan_master t, pl_loan_agreements p,mana0809.customer c" +
                 " where t.loan_id = p.loan_id and t.customer_id=c.cust_id and t.loan_status <> 0 ", DbConnectionHandler.SQLMode.Query, null);
                if (_prop !=null)
                {
                    Response.resultset = _prop;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "success";
                    Response.status.flag = ProcessStatus.success;

                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No data found";
                    Response.status.flag = ProcessStatus.success;
                }
                return Response;
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
                return Response;
            }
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

                    //query = "select t.loan_id loan_id,t.customer_id CUST_ID,t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')  order by t.customer_name";

                    query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a,lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and t.loan_status <> 0 and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.loan_id=r.loan_no order by t.customer_name";

                }
                else if (loanSearchRequest.SEARCH_TYPE == "PHONE2")
                {
                    //query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a, mana0809.customer p  where a.customer_id = t.customer_id and p.cust_id= a.customer_id and t.loan_status <> 0  and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                    query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a, mana0809.customer p, lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and p.cust_id = a.customer_id and t.loan_status <> 0 and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = r.loan_no order by t.customer_name";

                }
                else
                {
                    //   query = "select t.loan_id loan_id,t.customer_id, t.customer_name customer_name,  t.loan_amount loan_amount, t.loan_date loan_date from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                    //query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a  where a.customer_id = t.customer_id and  t.loan_status <> 0  and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                    query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a,lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and t.loan_status <> 0 and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = r.loan_no order by t.customer_name;";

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

        public Agreement_Status_Response updatestatus(Agreement_Status_Request request)
        {
            Agreement_Status_Response response = new Agreement_Status_Response();

            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("insert into  lms_los.pl_agreement_status(LOAN_ID,DOC_ID,STATUS,ENTENTER_DATE) values('" + request.loan_id + "','" + request.doc_id + "'," + request.status + ",sysdate)");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Insertion Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }


    }
}
