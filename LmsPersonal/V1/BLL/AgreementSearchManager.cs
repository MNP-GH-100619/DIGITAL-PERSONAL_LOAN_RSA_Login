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
    public class AgreementSearchManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public AgreementSearchResponse AgreementSearch(AgreementSearchRequest Request)
        {
            AgreementSearchResponse Response = new AgreementSearchResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                if (Request.SEARCH_TYPE == "LOAN_ID")
                {
                    // query = "select t.loan_id loan_id,t.customer_id,t.customer_name customer_name, t.loan_amount loan_amount, t.loan_date loan_date from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";

                    //query = "select t.loan_id loan_id,t.customer_id CUST_ID,t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "')  order by t.customer_name";
                    string CustId = objDbConnectionHandler.GetRecord<string>("select t.customer_id from pl_loan_master t where t.loan_status <> 0 and " + Request.SEARCH_TYPE + " like ('%" + Request.SEARCH_DATA + "')", DbConnectionHandler.SQLMode.Query, null);

                    //query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a,lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and t.loan_status <> 0 and " + loanSearchRequest.SEARCH_TYPE + " like ('%" + loanSearchRequest.SEARCH_DATA + "') and t.loan_id=r.loan_no order by t.customer_name";
                    query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a, lms_los.TBL_NACH_REGISTRATION r,lms_los.pl_loan_master p where t.customer_id='" + CustId + "' and a.customer_id = t.customer_id and t.customer_id=p.customer_id and t.loan_status <> 0 and p.loan_id = r.loan_no order by t.customer_name";

                }
                //else if (Request.SEARCH_TYPE == "PHONE2")
                //{
                //    //query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a, mana0809.customer p  where a.customer_id = t.customer_id and p.cust_id= a.customer_id and t.loan_status <> 0  and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                //    query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a, mana0809.customer p, lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and p.cust_id = a.customer_id and t.loan_status <> 0 and p." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = r.loan_no order by t.customer_name";

                //}
                //else
                //{
                //    //   query = "select t.loan_id loan_id,t.customer_id, t.customer_name customer_name,  t.loan_amount loan_amount, t.loan_date loan_date from pl_loan_master t,pl_customer a where a.customer_id = t.customer_id and t.loan_status <> 0  and " + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.firm_id = " + loanSearchRequest.FIRM_ID + " and t.product_id = " + loanSearchRequest.PRODUCT_ID + " order by t.customer_name";
                //    //query = "select t.loan_id loan_id,t.customer_id CUST_ID, t.customer_name CUST_NAME,  t.loan_amount loan_amount, t.loan_date LOAN_DATE from pl_loan_master t,pl_customer a  where a.customer_id = t.customer_id and  t.loan_status <> 0  and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%')  order by t.customer_name";
                //    query = "select t.loan_id loan_id, t.customer_id CUST_ID, t.customer_name CUST_NAME, t.loan_amount loan_amount, t.loan_date LOAN_DATE, r.application_id APPL_ID from pl_loan_master t, pl_customer a,lms_los.TBL_NACH_REGISTRATION r where a.customer_id = t.customer_id and t.loan_status <> 0 and t." + loanSearchRequest.SEARCH_TYPE + " like upper('%" + loanSearchRequest.SEARCH_DATA + "%') and t.loan_id = r.loan_no order by t.customer_name;";

                //}
                List<AgreementSearchProperties> DataList = objDbConnectionHandler.GetRecords<AgreementSearchProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (DataList.Count() > 0)
                {
                    Response.DataList = DataList;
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
    }
}
