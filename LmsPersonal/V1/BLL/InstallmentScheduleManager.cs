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
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Response;

namespace LMSAPI.V1.BLL
{
    public class InstallmentScheduleManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       
    
        public InstallmentScheduleResponse GetInstallmentSchedule(InstallmentScheduleRequest _installmentScheduleRequest)
        {
            InstallmentScheduleResponse installmentScheduleResponse = new InstallmentScheduleResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //string query = "select * from table(fn_pl_installment_schedule(" + _installmentScheduleRequest.LOAN_AMT + "," + _installmentScheduleRequest.TENURE + "," + _installmentScheduleRequest.ROI + ",'" + _installmentScheduleRequest.TENURE_DTLS + "'," + _installmentScheduleRequest.SCHEME_ID + "))";
                string query = "select t.installment_no,t.due_date,t.installment_amount,t.principal_amount,t.interest_amount,t.opening_balance from pl_loan_installment_dtl t where loan_id = '" + _installmentScheduleRequest.TENURE_DTLS+"' order by t.installment_no";
                List<InstallmentScheduleProperties> instScheduleList = objDbConnectionHandler.GetRecords<InstallmentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (instScheduleList.Count() > 0)
                {
                    installmentScheduleResponse.instScheduleList = instScheduleList;
                    installmentScheduleResponse.status.code = APIStatus.success;
                    installmentScheduleResponse.status.message = "Success";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    installmentScheduleResponse.status.code = APIStatus.no_Data_Found;
                    installmentScheduleResponse.status.message = "No Data Found";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }               
            }
            catch (Exception ex)
            {
                installmentScheduleResponse.status.flag = ProcessStatus.failed;
                installmentScheduleResponse.status.code = APIStatus.exception;
                installmentScheduleResponse.status.message = ex.Message;
            }
            return installmentScheduleResponse;
        }
        public InstallmentScheduleResponse getInstallmentScheduleForAgreement(InstallmentScheduleRequest _installmentScheduleRequest)
        {
            InstallmentScheduleResponse installmentScheduleResponse = new InstallmentScheduleResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select * from table(lms_los.fn_pl_installment_schedule1(" + _installmentScheduleRequest.LOAN_AMT + "," + _installmentScheduleRequest.TENURE + "," + _installmentScheduleRequest.ROI + ",'" + _installmentScheduleRequest.TENURE_DTLS + "'," + _installmentScheduleRequest.SCHEME_ID + "))";
                //string query = "select t.installment_no,t.due_date,t.installment_amount,t.principal_amount,t.interest_amount,t.opening_balance from pl_loan_installment_dtl t where loan_id = '" + _installmentScheduleRequest.TENURE_DTLS + "' order by t.installment_no";
                List<InstallmentScheduleProperties> instScheduleList = objDbConnectionHandler.GetRecords<InstallmentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (instScheduleList.Count() > 0)
                {
                    installmentScheduleResponse.instScheduleList = instScheduleList;
                    installmentScheduleResponse.status.code = APIStatus.success;
                    installmentScheduleResponse.status.message = "Success";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    installmentScheduleResponse.status.code = APIStatus.no_Data_Found;
                    installmentScheduleResponse.status.message = "No Data Found";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                installmentScheduleResponse.status.flag = ProcessStatus.failed;
                installmentScheduleResponse.status.code = APIStatus.exception;
                installmentScheduleResponse.status.message = ex.Message;
            }
            return installmentScheduleResponse;
        }
        public getDetailsForAgreementResponse getDetailsForAgreement(getDetailsForAgreementRequest _Request)
        {
            getDetailsForAgreementResponse Response = new getDetailsForAgreementResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                
                string query = "select  lms_los.fn_getdtlsforagreement('"+ _Request.LOAN_AMT+ "',"+ _Request.TENURE + "," + _Request.ROI + ",'"+ _Request.customerid +"') from dual";
                string res = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (res!="")
                {
                    string[] reslt = res.Split('^');
                    Response.totintchg = Convert.ToDecimal(reslt[0]);
                    Response.upfrontchg = Convert.ToDecimal(reslt[1]);
                    Response.otherschg = Convert.ToDecimal(reslt[2]);
                    Response.netdisbamt = Convert.ToDecimal(reslt[3]);
                    Response.totamttobepaid = Convert.ToDecimal(reslt[4]);
                    Response.apr = Convert.ToDecimal(reslt[5]);
                    Response.repayfreqpr = reslt[6];
                    Response.noofrepay = Convert.ToDecimal(reslt[7]);
                    Response.annualpenalchg = Convert.ToDecimal(reslt[8]);
                    Response.processfeert = Convert.ToDecimal(reslt[9]);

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
        public InstallmentScheduleResponse GetInstallmentScheduleNew(InstallmentScheduleRequest _installmentScheduleRequest)
        {
            InstallmentScheduleResponse installmentScheduleResponse = new InstallmentScheduleResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                //string query = "select * from table(fn_pl_installment_schedule(" + _installmentScheduleRequest.LOAN_AMT + "," + _installmentScheduleRequest.TENURE + "," + _installmentScheduleRequest.ROI + ",'" + _installmentScheduleRequest.TENURE_DTLS + "'," + _installmentScheduleRequest.SCHEME_ID + "))";
                string query = "select t.installment_no,t.due_date,t.installment_amount,t.principal_amount,t.interest_amount,t.principal_amount+t.closing_balance opening_balance from mana0809.pl_loan_installment_dtl t where loan_id = '" + _installmentScheduleRequest.TENURE_DTLS + "' order by t.installment_no";
                List<InstallmentScheduleProperties> instScheduleList = objDbConnectionHandler.GetRecords<InstallmentScheduleProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (instScheduleList.Count() > 0)
                {
                    installmentScheduleResponse.instScheduleList = instScheduleList;
                    installmentScheduleResponse.status.code = APIStatus.success;
                    installmentScheduleResponse.status.message = "Success";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    installmentScheduleResponse.status.code = APIStatus.no_Data_Found;
                    installmentScheduleResponse.status.message = "No Data Found";
                    installmentScheduleResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                installmentScheduleResponse.status.flag = ProcessStatus.failed;
                installmentScheduleResponse.status.code = APIStatus.exception;
                installmentScheduleResponse.status.message = ex.Message;
            }
            return installmentScheduleResponse;
        }
        public getDetailsForAgreementResponse getDetailsForAgreementExistLoans(getDetailsForAgreementRequest _Request)
        {
            getDetailsForAgreementResponse Response = new getDetailsForAgreementResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string query = "select  lms_los.fn_getdtlsforagreement1x('" + _Request.LOAN_AMT + "'," + _Request.TENURE + "," + _Request.ROI + ",'" + _Request.customerid + "') from dual";
                string res = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (res != "")
                {
                    string[] reslt = res.Split('^');
                    Response.totintchg = Convert.ToDecimal(reslt[0]);
                    Response.upfrontchg = Convert.ToDecimal(reslt[1]);
                    Response.otherschg = Convert.ToDecimal(reslt[2]);
                    Response.netdisbamt = Convert.ToDecimal(reslt[3]);
                    Response.totamttobepaid = Convert.ToDecimal(reslt[4]);
                    Response.apr = Convert.ToDecimal(reslt[5]);
                    Response.repayfreqpr = reslt[6];
                    Response.noofrepay = Convert.ToDecimal(reslt[7]);
                    Response.annualpenalchg = Convert.ToDecimal(reslt[8]);
                    Response.processfeert = Convert.ToDecimal(reslt[9]);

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
