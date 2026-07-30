using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class AgreementDownloadManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public GetLoansForAgreementDownloadResponse GetLoansForAgreementDownload(GetLoansForAgreementDownloadRequest Request)
        {
            GetLoansForAgreementDownloadResponse Response = new GetLoansForAgreementDownloadResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                //query = "select t.* from mana0809.pl_loan_master t where to_date(t.loan_date)>=to_date('" + Convert.ToDateTime(Request.FromDate).ToString("dd/MMM/yyyy") + "') and to_date(t.loan_date)<=to_date('" + Convert.ToDateTime(Request.ToDate).ToString("dd/MMM/yyyy") + "') and t.loan_id not in  (34200,34201,32104) and t.loan_id>32171 order by t.loan_id";
                //query = "select t.* from mana0809.pl_loan_master t where to_date(t.loan_date)>=to_date('" + Convert.ToDateTime(Request.FromDate).ToString("dd/MMM/yyyy") + "') and to_date(t.loan_date)<=to_date('" + Convert.ToDateTime(Request.ToDate).ToString("dd/MMM/yyyy") + "') and t.loan_id not in  (35434,36390) and t.loan_id>=38923 order by t.loan_id";
                query = "select t.* from mana0809.pl_loan_master t where to_date(t.loan_date)>=to_date('" + Convert.ToDateTime(Request.FromDate).ToString("dd/MMM/yyyy") + "') and to_date(t.loan_date)<=to_date('" + Convert.ToDateTime(Request.ToDate).ToString("dd/MMM/yyyy") + "') and t.product_id=69 and t.loan_id in (select e.loan_id from LOANNUMBER e)	order by t.loan_id";

                List<GetLoansForAgreementDownloadProperties> DataList = objDbConnectionHandler.GetRecords<GetLoansForAgreementDownloadProperties>(query, DbConnectionHandler.SQLMode.Query, null);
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

        public AgreementResponse GetDetailsForAgreementDownload(GetDetailsForAgreementDownloadRequest agreementDataRequest)
        {
           // ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            AgreementResponse agreementResponse = new AgreementResponse();
            string strOutMsg;
            List<string> cmd = new List<string>();
            try
            {
                string query = "select lms_los.fn_pl_agreement_dtls('" + agreementDataRequest.loanid + "') from dual";
                string message = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                agreementResponse.Flag = 1;
                agreementResponse.AgreementDetails = message;

                agreementResponse.status.flag = ProcessStatus.success;
                agreementResponse.status.code = APIStatus.success;
                agreementResponse.status.message = "Success";
            }
            catch (Exception ex)
            {

                strOutMsg = ex.Message;
                agreementResponse.Flag = 0;
                agreementResponse.AgreementDetails = "";
            }
            return agreementResponse;
        }

        public AgreementResponse GetDigitalSign(GetDetailsForAgreementDownloadRequest agreementDataRequest)
        {
            // ServicePointManager.SecurityProtocol = (SecurityProtocolType)768 | (SecurityProtocolType)3072;
            AgreementResponse agreementResponse = new AgreementResponse();
            string strOutMsg;
            List<string> cmd = new List<string>();
            try
            {
                string query = "select 'Signed by:'|| a.customer_name ||'^0^0^0^0^0^0^'||TO_CHAR(a.loan_date,'dd-MON-YYYY') || ' " +
                    "Reason : Manappuram Personal Loan agreement by " +
                    "Manappuram Finance " +
                    "eSsigned using Aadhaar (digio.in) " +
                    "Date: '|| TO_CHAR(A.ENTERED_dATE,'YYYY-MM-DD HH:MI:SS')||' IST'" +
                    "from mana0809.pl_loan_master a  where a.loan_id in ('"+ agreementDataRequest.loanid + "')";
                string message = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                agreementResponse.Flag = 1;
                agreementResponse.AgreementDetails = message;

                agreementResponse.status.flag = ProcessStatus.success;
                agreementResponse.status.code = APIStatus.success;
                agreementResponse.status.message = "Success";
            }
            catch (Exception ex)
            {

                strOutMsg = ex.Message;
                agreementResponse.Flag = 0;
                agreementResponse.AgreementDetails = "";
            }
            return agreementResponse;
        }
        public GetAgreementDetailsResponse GetAgreementDtl(GetAgreementDetailsRequest agreementDtlRequest)
        {
            GetAgreementDetailsResponse agreementDtlResponse = new GetAgreementDetailsResponse();
            try
            {
                int cnt;
                string qry = "select l.Loan_id from mana0809.pl_Loan_master l where l.loan_id='" + agreementDtlRequest.Loanid.Trim() + "'";
                cnt = objDbConnectionHandler.GetRecord<int>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (cnt > 0)
                {

                    string query = "select t.url from lms_los.LOAN_AGREEMENT t where '" + agreementDtlRequest.Loanid + "' between t.min_range and t.max_range";
                    string data = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                    if (data!=null)
                    {
                        
                        agreementDtlResponse.url = data;
                        agreementDtlResponse.status.flag = ProcessStatus.success;
                        agreementDtlResponse.status.code = APIStatus.success;
                        agreementDtlResponse.status.message = "Success";
                    }
                    else
                    {
                        agreementDtlResponse.status.code = APIStatus.no_Data_Found;
                        agreementDtlResponse.status.message = "No Data Found";
                        agreementDtlResponse.status.flag = ProcessStatus.success;
                    }
                }
                else
                {
                    agreementDtlResponse.status.code = APIStatus.no_Data_Found;
                    agreementDtlResponse.status.message = "Invalid Loanid";
                    agreementDtlResponse.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                agreementDtlResponse.status.flag = ProcessStatus.failed;
                agreementDtlResponse.status.code = APIStatus.exception;
                agreementDtlResponse.status.message = ex.Message;

            }
            return agreementDtlResponse;
        }
    }
}
