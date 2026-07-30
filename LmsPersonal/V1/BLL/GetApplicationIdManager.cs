using Dapper;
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
    public class GetApplicationIdManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ApplicationidResponse GetDtl(ApplicationidRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ApplicationidResponse response = new ApplicationidResponse();
            try
            {

               

                
                    string application_id = objDbConnectionHandler.GetRecord<string>("select k.value from lms_los.key_master k where k.firm_id=1  and k.branch_id=0 and k.module_id=3 and k.key_id=150", DbConnectionHandler.SQLMode.Query, null);
                    string querry = objDbConnectionHandler.GetRecord<string>("update lms_los.key_master k set k.value=k.value+1 where k.firm_id=1 and k.branch_id=0 and k.module_id=3 and k.key_id=150", DbConnectionHandler.SQLMode.Query, null);


                     int result = 0;
                     DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                     DynamicParameters dynamicParameters = new DynamicParameters();
                     List<String> CMD = new List<string>();

                   CMD.Add("INSERT INTO lms_los.PL_APPLICATION_DTL (APPLICATION_ID, RATE_OF_INTEREST, TENURE, CUSTOMER_ID, LOAN_AMOUNT, CUSTOMER_NAME, INSURANCE_AMOUNT, SCHEME_ID, EMI_AMOUNT, GST, TOTAL_INTEREST, TOTAL_PAYABLE, PROCESSING_FEE, NET_RECEIVABLE, REMARKS) VALUES ('" + application_id + "','" + Request.RATE_OF_INTEREST + "','" + Request.TENURE + "','" + Request.customer_id + "','" + Request.LOAN_AMOUNT + "','" + Request.CUSTOMER_NAME + "','" + Request.INSURANCE_AMOUNT + "','" + Request.SCHEME_ID + "','" + Request.EMI_AMOUNT + "','" + Request.GST + "','" + Request.TOTAL_INTEREST + "','" + Request.TOTAL_PAYABLE + "',  '" + Request.PROCESSING_FEE + "','" + Request.NET_RECEIVABLE + "','" + Request.REMARKS + "')");
                   dynamicParameterList[0] = dynamicParameters;
                   result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);


                    if (result != 0)
                    {

                      response.application_id = application_id;
                      response.status.code = APIStatus.success;
                      response.status.message = "Success";
                      response.status.flag = ProcessStatus.success;
                    }
                  else
                  {
                      response.status.code = APIStatus.no_Data_Found;
                      response.status.message = "Failed to insert";
                      response.status.flag = ProcessStatus.failed;
                  }



                
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return response;
        }



        public DtlResponse CustomerDtl(CustomerDtlRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DtlResponse response = new DtlResponse();
            try
            {
                int result = 0;
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                List<String> CMD = new List<string>();


                CMD.Add("INSERT INTO lms_los.pl_customer_dtl (APPLICATION_ID, NAME, FATHER_NAME, MOTHER_NAME, DOB, GENDER, ADDRESS, PINCODE, LANDMARK, HOME_DISTANCE, JOB_TITLE, OFFICE_ADDRESS, OFFICE_CONTACT_NUMBER, OFFICE_PINCODE, MONTHLY_INCOME, MONTHLY_FAMILY_INCOME, EMAIL, HOME_CATEGORY, EMPLOYMENT_CATEGORY,ENTERED_DATE, employment_sector, office_name) " +
               "VALUES (:APPLICATION_ID, :NAME, :FATHER_NAME, :MOTHER_NAME, TO_DATE(:DOB, 'DD-MM-YYYY'), :GENDER, :ADDRESS, :PINCODE, :LANDMARK, :HOME_DISTANCE, :JOB_TITLE, :OFFICE_ADDRESS, :OFFICE_CONTACT_NUMBER, :OFFICE_PINCODE, :MONTHLY_INCOME, :MONTHLY_FAMILY_INCOME, :EMAIL, :HOME_CATEGORY, :EMPLOYMENT_CATEGORY,sysdate, :employment_sector, :office_name)");

                dynamicParameterList[0] = dynamicParameters;
                dynamicParameters.Add("APPLICATION_ID", Request.APPLICATION_ID);
                dynamicParameters.Add("NAME", Request.NAME);
                dynamicParameters.Add("FATHER_NAME", Request.FATHER_NAME);
                dynamicParameters.Add("MOTHER_NAME", Request.MOTHER_NAME);
                dynamicParameters.Add("DOB", Request.DOB);
                dynamicParameters.Add("GENDER", Request.GENDER);
                dynamicParameters.Add("ADDRESS", Request.ADDRESS);
                dynamicParameters.Add("PINCODE", Request.PINCODE);
                dynamicParameters.Add("LANDMARK", Request.LANDMARK);
                dynamicParameters.Add("HOME_DISTANCE", Request.HOME_DISTANCE);
                dynamicParameters.Add("JOB_TITLE", Request.JOB_TITLE);
                dynamicParameters.Add("OFFICE_ADDRESS", Request.OFFICE_ADDRESS);
                dynamicParameters.Add("OFFICE_CONTACT_NUMBER", Request.OFFICE_CONTACT_NUMBER);
                dynamicParameters.Add("OFFICE_PINCODE", Request.OFFICE_PINCODE);
                dynamicParameters.Add("MONTHLY_INCOME", Request.MONTHLY_INCOME);
                dynamicParameters.Add("MONTHLY_FAMILY_INCOME", Request.MONTHLY_FAMILY_INCOME);
                dynamicParameters.Add("EMAIL", Request.EMAIL);
                dynamicParameters.Add("HOME_CATEGORY", Request.HOME_CATEGORY);
                dynamicParameters.Add("EMPLOYMENT_CATEGORY", Request.EMPLOYMENT_CATEGORY);
                dynamicParameters.Add("ENTERED_DATE");
                dynamicParameters.Add("employment_Sector", Request.employment_Sector);
                dynamicParameters.Add("office_name", Request.office_name);




                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);


                if (result > 0)
                {
                    int result1;
                    string q1 = "insert into lms_los.pl_customer_vch_dtls (application_id, add_contact_no , cut_whatsapp_no, vehicle_type , vehicle_registration_no , loan_purpose , remark ) values('" + Request.APPLICATION_ID + "'," + Request.add_contact_no + "," + Request.cut_whatsapp_no + ",'" + Request.vehicle_type + "','" + Request.vehicle_registration_no + "','" + Request.loan_purpose + "','" + Request.remark + "')";
                    result1 = objDbConnectionHandler.ExecuteNonQuery(q1, DbConnectionHandler.SQLMode.Query, null);
                    if (result1 > 1)
                    {

                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.message = "Failed to insert";
                        response.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Failed to insert";
                    response.status.flag = ProcessStatus.failed;

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return response;
        }



        public DtlResponse NomineeDtl(NomineeRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DtlResponse response = new DtlResponse();
            try
            {
                int result = 0;
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                List<String> CMD = new List<string>();



                CMD.Add("INSERT INTO lms_los.pl_nominee_dtl (APPLICATION_ID, NAME, NOMINEE_NAME, NOMINEE_ADDRESS, RELATIONSHIP, NOMINEE_DOB, GENDER, NOMINEE_PINCODE) " +
               "VALUES (:APPLICATION_ID, :NAME, :NOMINEE_NAME, :NOMINEE_ADDRESS, :RELATIONSHIP, TO_DATE(:NOMINEE_DOB, 'DD-MM-YYYY'), :GENDER, :NOMINEE_PINCODE)");

                dynamicParameters.Add("APPLICATION_ID", Request.APPLICATION_ID);
                dynamicParameters.Add("NAME", Request.NAME);
                dynamicParameters.Add("NOMINEE_NAME", Request.NOMINEE_NAME);
                dynamicParameters.Add("NOMINEE_ADDRESS", Request.NOMINEE_ADDRESS);
                dynamicParameters.Add("RELATIONSHIP", Request.RELATIONSHIP);
                dynamicParameters.Add("NOMINEE_DOB", Request.NOMINEE_DOB);
                dynamicParameters.Add("GENDER", Request.GENDER);
                dynamicParameters.Add("NOMINEE_PINCODE", Request.NOMINEE_PINCODE);
               // dynamicParameters.Add("ENTERED_DATE");



                dynamicParameterList[0] = dynamicParameters;




                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);


                if (result != 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Failed to insert";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return response;
        }


        public DtlResponse QuestionDetails(QuestionRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DtlResponse response = new DtlResponse();
            try
            {

                int result = 0;
                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                DynamicParameters dynamicParameters = new DynamicParameters();
                List<String> CMD = new List<string>();


                CMD.Add("INSERT INTO lms_los.PL_QUESTION_DTL (APPLICATION_ID,QUESTION1,QUESTION2,QUESTION3,QUESTION4,QUESTION5,QUESTION6,QUESTION7,QUESTION8,QUESTION9,QUESTION10,QUESTION11,ENTERED_DATE) VALUES ('" + Request.Application_Id + "','" + Request.Question1 + "','" + Request.Question2 + "','" + Request.Question3 + "','" + Request.Question4 + "','" + Request.Question5 + "','" + Request.Question6 + "','" + Request.Question7 + "','" + Request.Question8 + "','" + Request.Question9 + "','" + Request.Question10 + "','" + Request.Question11 + "',sysdate)");
                dynamicParameterList[0] = dynamicParameters;


                result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);


                if (result != 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Failed to insert";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return response;
        }


        public FetchTenureResponce FetchTenure(FetchTenureRequest _FetchTenureRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            FetchTenureResponce _FetchTenureResponce = new FetchTenureResponce();
            try
            {
                int result = 0;
                result = objDbConnectionHandler.GetRecord<int>("select * from (lms_los.fn_interest('" + _FetchTenureRequest.CUSTOMER_ID + "','" + _FetchTenureRequest. LOAN_AMOUNT + "'))", DbConnectionHandler.SQLMode.Query, null);

                if (result != 0)
                {

                    _FetchTenureResponce.status.code = APIStatus.success;
                    _FetchTenureResponce.status.message = "Success";
                    _FetchTenureResponce.status.flag = ProcessStatus.success;
                }
                else
                {
                    _FetchTenureResponce.status.code = APIStatus.no_Data_Found;
                    _FetchTenureResponce.status.message = "Failed to insert";
                    _FetchTenureResponce.status.flag = ProcessStatus.failed;
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return _FetchTenureResponce;
        }
        public FetchInterestRateResponce FetchInterestRate(FetchInterestRateResquest _FetchInterestRateResquest)
        {
            FetchInterestRateResponce _FetchInterestRateResponce = new FetchInterestRateResponce();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                int result = 0;

                string rdt = "select TENURE,INTEREST_RATE from  table(lms_los.fn_interest ('" + _FetchInterestRateResquest.CUSTOMER_ID + "','" + _FetchInterestRateResquest.LOAN_AMOUNT + "','" + _FetchInterestRateResquest.TENURE + "','" + _FetchInterestRateResquest.type_id + "'))";
                List<FetchInterestRateProperties> chargeProperties = objDbConnectionHandler.GetRecords<FetchInterestRateProperties>(rdt, DbConnectionHandler.SQLMode.Query, null);

               // result = objDbConnectionHandler.GetRecord<int>("select * from(fn_interest ('" + _FetchInterestRateResquest.CUSTOMER_ID + "','" + _FetchInterestRateResquest.LOAN_AMOUNT + "','" + _FetchInterestRateResquest.TENURE + "','"+ _FetchInterestRateResquest .type_id+ "'))", DbConnectionHandler.SQLMode.Query, null);


                if (chargeProperties.Count>0)
                {
                    _FetchInterestRateResponce.list = chargeProperties;
                    _FetchInterestRateResponce.status.code = APIStatus.success;
                    _FetchInterestRateResponce.status.message = "Success";
                    _FetchInterestRateResponce.status.flag = ProcessStatus.success;
                }
                else
                {
                    _FetchInterestRateResponce.status.code = APIStatus.no_Data_Found;
                    _FetchInterestRateResponce.status.message = "Failed to insert";
                    _FetchInterestRateResponce.status.flag = ProcessStatus.failed;
                }

            }
            catch(Exception ex)
            {
                throw ex;
            }
            return _FetchInterestRateResponce;



        }

        public CustMobileResponse getmobdata(CustMobileRequest Request)
        {
            CustMobileResponse Response = new CustMobileResponse();

            try
            {

                string q1 = "select v.phone1,v.phone2 from vw_mobile_no v where v.CUST_ID='" + Request.cust_id + "'";
                List<MobileDataProperties> moblielist = objDbConnectionHandler.GetRecords<MobileDataProperties>(q1, DbConnectionHandler.SQLMode.Query, null);
                foreach (var mobile in moblielist)
                {
                    string p1 = Convert.ToString(mobile.phone1);
                    string p2 = Convert.ToString(mobile.phone2);
                    string p3 = Convert.ToString(Request.Mobile_No);
                    if (p1 == p2 & p2 == p3 & p3 == p1)
                    {
                        Response.Message = "Already Existing Phoneno";
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.success;

                    }
                    else
                    {
                        Response.Message = "Not Existing";
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                        Response.status.code = APIStatus.no_Data_Found;

                    }

                }


            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Response;



        }

    }
 
}
