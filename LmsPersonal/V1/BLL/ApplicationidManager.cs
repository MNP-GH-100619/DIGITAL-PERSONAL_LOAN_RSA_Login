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
    public class ApplicationidManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public GetApplicationidResponse Get(GetApplicationidRequest _getApplicationidRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            GetApplicationidResponse response = new GetApplicationidResponse();
            try
            {
                string query = "select application_id from loan_master where loan_id='" + _getApplicationidRequest.loan_id + "'";
                string application_id = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                if (application_id != null)
                {
                    response.application_id = application_id;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }

            return response;
        }

        public FetchTenureNewResponce Gett(FetchTenureNewRequest _FetchTenureNewRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            FetchTenureNewResponce response = new FetchTenureNewResponce();
            try
            {
                string query = "select t.* from table(lms_los.fn_get_pl_scheme('"+ _FetchTenureNewRequest.custome_id+ "'," + _FetchTenureNewRequest.amount + ")) t";
                response.list = objDbConnectionHandler.GetRecords<FetchInterestRateProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (response.list.Count>0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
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
