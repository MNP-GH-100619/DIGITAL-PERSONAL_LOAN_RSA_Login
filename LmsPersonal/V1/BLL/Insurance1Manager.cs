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
    public class Insurance1Manager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public Insurance1Response InsuranceDetails(Insurance1Request Request)
        {
            Insurance1Response Response = new Insurance1Response();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                
                DynamicParameters param1 = new DynamicParameters();
               
                param1.Add("output", null, DbType.String, ParameterDirection.Output, 4000);

                objDbConnectionHandler.ExecuteNonQuery("lms_los.sp_insurance_details", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                //Response.InsuranceDetails=param1.Get<string>("output");
                string outputmessage= param1.Get<string>("output");
                if (outputmessage != null)
                {
                    Response.InsuranceDetails = outputmessage;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Failed";
                    Response.status.flag = ProcessStatus.failed;
                    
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
        public GetInsuranceResponse GetInsuranceDetails()
        {
            GetInsuranceResponse getInsuranceResponse = new GetInsuranceResponse();
            try
            {
                string query = string.Empty;
                query = "select t.loan_no,t.amount,t.type,t.value_dt,t.customer_id,t.customer_name,t.customer_address,t.customer_state,t.customer_pin,t.customer_dob,t.loan_amount,t.nominee_name,t.nominee_relation,t.nominee_dob,t.nominee_adree,t.customer_gender,t.nominee_gender,t.customer_salutation,t.nominee_salutation,t.period,t.interest_rate,t.pincode,t.statecode,t.relation,t.utr,t.date1 from lms_los.PL_INSURANCEDATACP t";
                List<GetInsuranceProperties> Insurancelist = objDbConnectionHandler.GetRecords<GetInsuranceProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Insurancelist != null)
                {
                    getInsuranceResponse.Insurancelist = Insurancelist;
                    getInsuranceResponse.status.code = APIStatus.success;
                    getInsuranceResponse.status.message = "Success";
                    getInsuranceResponse.status.flag = ProcessStatus.success;
                    return getInsuranceResponse;
                }
                else
                {
                    getInsuranceResponse.status.code = APIStatus.no_Data_Found;
                    getInsuranceResponse.status.message = "No Data Found";
                    getInsuranceResponse.status.flag = ProcessStatus.success;
                    return getInsuranceResponse;
                }
            }
            catch (Exception ex)
            {
                getInsuranceResponse.status.flag = ProcessStatus.failed;
                getInsuranceResponse.status.code = APIStatus.exception;
                getInsuranceResponse.status.message = ex.Message;
                return getInsuranceResponse;
            }
        }
    }
}
