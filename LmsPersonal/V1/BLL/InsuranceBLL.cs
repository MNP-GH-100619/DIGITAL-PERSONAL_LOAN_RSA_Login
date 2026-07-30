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
    public class InsuranceBLL
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();


        public InsuranceResponse GetCalculateInsurance(CalculateInsuranceRequest _calculateInsuranceRequest)
        {
            InsuranceResponse insuranceResponse = new InsuranceResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select  lms_los.fn_pl_calculate_insurance('" + _calculateInsuranceRequest.CustomerId + "'," + _calculateInsuranceRequest.LOAN_AMT + "," + _calculateInsuranceRequest.TENURE + ",to_date('" + _calculateInsuranceRequest.DOB.ToShortDateString() + "','MM-dd-yyyy')) from dual";
                decimal insAmt = objDbConnectionHandler.ExecuteScalar<decimal>(query, DbConnectionHandler.SQLMode.Query, null);
                if (insAmt!= 0)
                {
                    insuranceResponse.insuranceAmt = insAmt;
                    insuranceResponse.status.code = APIStatus.success;
                    insuranceResponse.status.message = "Success";
                    insuranceResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    insuranceResponse.status.code = APIStatus.no_Data_Found;
                    insuranceResponse.status.message = "No Data Found";
                    insuranceResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                insuranceResponse.status.flag = ProcessStatus.failed;
                insuranceResponse.status.code = APIStatus.exception;
                insuranceResponse.status.message = ex.Message;
            }
            return insuranceResponse;
        }
        public InsurancePostResponse AddInsuranceDtls(InsuranceRequest _insuranceRequest)
        {
            InsurancePostResponse insurancePostResponse = new InsurancePostResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("applicationid", _insuranceRequest.Applicationid, DbType.Int64, ParameterDirection.Input);
                param1.Add("loanid", _insuranceRequest.LOAN_ID, DbType.Int32, ParameterDirection.Input);
                param1.Add("CUSTOMERID", _insuranceRequest.CUSTOMERID, DbType.String, ParameterDirection.Input,100);
                param1.Add("CUSTOMERDOB", _insuranceRequest.CUSTOMERDOB, DbType.DateTime, ParameterDirection.Input);
                param1.Add("NOMINEENAME", _insuranceRequest.NOMINEENAME, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("NOMINEERELATION", _insuranceRequest.NOMINEERELATION, DbType.Int32, ParameterDirection.Input);
                param1.Add("NOMINEEDOB", _insuranceRequest.NOMINEEDOB, DbType.DateTime, ParameterDirection.Input);
                param1.Add("NOMINEEGENDER", _insuranceRequest.NOMINEEGENDER, DbType.Int32, ParameterDirection.Input);
                param1.Add("GUARDIANNAME", _insuranceRequest.GUARDIANNAME, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("GUARDIAN_RELATION", _insuranceRequest.GUARDIAN_RELATION, DbType.Int32, ParameterDirection.Input);
                param1.Add("GUARDIAN_PHONE", _insuranceRequest.GUARDIAN_PHONE, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("GUARDIAN_DOB", _insuranceRequest.GUARDIAN_DOB, DbType.DateTime, ParameterDirection.Input);
                param1.Add("INSURANCE_NO", _insuranceRequest.INSURANCE_NO, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("INSURANCE_AMOUNT", _insuranceRequest.INSURANCE_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("GST_AMOUNT", _insuranceRequest.GST_AMOUNT, DbType.Decimal, ParameterDirection.Input);
                param1.Add("NomineeAddress", _insuranceRequest.NomineeAddress, DbType.String, ParameterDirection.Input,4000);
                param1.Add("NomineePinCode", _insuranceRequest.NomineePinCode, DbType.String, ParameterDirection.Input,4000);
                param1.Add("FatherName", _insuranceRequest.FatherName, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("Address", _insuranceRequest.Address, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("CustPin", _insuranceRequest.CustPin, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("LandMark", _insuranceRequest.LandMark, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("HomeDistance", _insuranceRequest.HomeDistance, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("HouseCategory", _insuranceRequest.HouseCategory, DbType.Int32, ParameterDirection.Input);
                param1.Add("EmploymentSector", _insuranceRequest.EmploymentSector, DbType.Int32, ParameterDirection.Input);
                param1.Add("EmploymentCategory", _insuranceRequest.EmploymentCategory, DbType.Int32, ParameterDirection.Input);
                param1.Add("JobTitle", _insuranceRequest.JobTitle, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("CompanyName", _insuranceRequest.CompanyName, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OfficeContact", _insuranceRequest.OfficeContact, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OfficeAddress", _insuranceRequest.OfficeAddress, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OfficePin", _insuranceRequest.OfficePin, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("MonthlyIncome", _insuranceRequest.MonthlyIncome, DbType.String, ParameterDirection.Input,1000);
                param1.Add("MonthlyFamilyIncome", _insuranceRequest.MonthlyFamilyIncome, DbType.String, ParameterDirection.Input,1000);
                param1.Add("CustPan", _insuranceRequest.CustPan, DbType.String, ParameterDirection.Input, 4000);
                param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                objDbConnectionHandler.ExecuteNonQuery("lms_los.sp_pl_insuranceDtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                strings = param1.Get<string>("OutputMessage").ToString();
                if (strings != "-1")
                {

                    insurancePostResponse.outputMessage = strings;
                    insurancePostResponse.status.code = APIStatus.success;
                    insurancePostResponse.status.message = "Success";
                    insurancePostResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    insurancePostResponse.outputMessage = strings;
                    insurancePostResponse.status.code = APIStatus.exception;
                    insurancePostResponse.status.message = "Failed";
                    insurancePostResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                insurancePostResponse.status.flag = ProcessStatus.failed;
                insurancePostResponse.status.code = APIStatus.exception;
                insurancePostResponse.status.message = ex.Message;
            }
            return insurancePostResponse;
        }
        public GetSchemeResponse GetScheme(GetSchemeRequest getSchemeRequest)
        {
            GetSchemeResponse getSchemeResponse = new GetSchemeResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select  lms_los.Fn_Scheme_select('" + getSchemeRequest.CustomerId + "'," + getSchemeRequest.TENURE + ",'" + getSchemeRequest.OtherDtls + "') from dual";
                string data = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (data != null)
                {
                    getSchemeResponse.data = data.ToString();
                    getSchemeResponse.status.code = APIStatus.success;
                    getSchemeResponse.status.message = "Success";
                    getSchemeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    getSchemeResponse.status.code = APIStatus.no_Data_Found;
                    getSchemeResponse.status.message = "No Data Found";
                    getSchemeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                getSchemeResponse.status.flag = ProcessStatus.failed;
                getSchemeResponse.status.code = APIStatus.exception;
                getSchemeResponse.status.message = ex.Message;
            }
            return getSchemeResponse;
        }
    }
}
