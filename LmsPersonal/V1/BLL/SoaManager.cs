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
    public class SoaManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public SoaResponse GetSoaDetails(SoaRequest Request)
        {
            SoaResponse Response = new SoaResponse();
            try
            {
                string query = string.Empty;
                query = "select t.npa_category,t.accounting_classification,t.npa_date,t.npa_release_date from lms_los.PL_NPA_CUSTOMERWISE t where t.loan_account_no="+ Request.loan_id+ "";
                List<SoaProperties> DataList = objDbConnectionHandler.GetRecords<SoaProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (DataList != null)
                {
                    Response.DataList = DataList;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
                return Response;
            }
        }
        public BounceChargeResponse GetBounceCharge(BounceChargeRequest Request)
        {
            BounceChargeResponse Response = new BounceChargeResponse();
            try
            {
                string query = string.Empty;
                query = "select sum(p.charge) charge from lms_los.pl_pending_charges p where p.loan_id="+ Request .loan_id+ "";
                List<BounceChargeProperties> DataList = objDbConnectionHandler.GetRecords<BounceChargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (DataList != null)
                {
                    Response.DataList = DataList;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                    return Response;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
                return Response;
            }
        }
        public GetChargeDtlResponse GetChargeDetails(GetChargeDtlRequest _getChargeDtlRequest)
        {
            GetChargeDtlResponse getChargeDtlResponse = new GetChargeDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = string.Empty;
                string chargeData = objDbConnectionHandler.GetRecord<string>("select lms_los.fn_pl_chargedtls(" + _getChargeDtlRequest.LOAN_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);

                if (chargeData != null)
                {
                    string[] loanDetails = chargeData.Split('|');
                    List<GetChargeDtlProperties> DataList = new List<GetChargeDtlProperties>();
                    GetChargeDtlProperties getChargeDtlProperties = new GetChargeDtlProperties();
                    getChargeDtlProperties.Foreclosure_charge = Convert.ToDecimal(loanDetails[0]);
                    getChargeDtlProperties.Loan_balance = Convert.ToDecimal(loanDetails[1]);
                    getChargeDtlProperties.Bounce_charge = Convert.ToDecimal(loanDetails[2]);
                    DataList.Add(getChargeDtlProperties);
                    getChargeDtlResponse.DataList = DataList;
                    getChargeDtlResponse.status.code = APIStatus.success;
                    getChargeDtlResponse.status.message = "Success";
                    getChargeDtlResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getChargeDtlResponse.status.code = APIStatus.no_Data_Found;
                    getChargeDtlResponse.status.message = "No Data Found";
                    getChargeDtlResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                getChargeDtlResponse.status.flag = ProcessStatus.failed;
                getChargeDtlResponse.status.code = APIStatus.exception;
                getChargeDtlResponse.status.message = ex.Message;
            }
            return getChargeDtlResponse;
        }
    }
}
