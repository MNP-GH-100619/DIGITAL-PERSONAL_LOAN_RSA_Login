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
    public class ReportsManager1
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public GetReportResponse1 GetReportsUser1(GetReportRequest1 request)
        {
            GetReportResponse1 response = new GetReportResponse1();
            string query = "";
            List<GetReportProperties1> result = new List<GetReportProperties1>();
            try
            {
                // query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON  from role_function_details t1, function_master t2 where t1.function_id = t2.function_id and (t1.status_id =4) and t2.product_id = "+ request.ProductID +"  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id and t4.emp_code = '"+ request.UserID +"') order by t1.function_id";
                //query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON,rpm.*  from role_function_details t1, function_master t2,tbl_report_master rpm where t1.function_id = t2.function_id   and (t1.status_id = 4)  and t2.product_id = " + request.ProductID + "  and upper(t2.function_name)=upper(rpm.report_name)  and t2.product_id=rpm.product_id  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id  and t4.emp_code = '" + request.UserID + "') and rpm.status=1 order by t1.function_id";
                //query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON,rpm.*  from role_function_details t1, function_master t2,tbl_report_master rpm where t1.function_id = t2.function_id   and (t1.status_id = 1)  and t2.product_id = " + request.ProductID + "  and upper(t2.function_name)=upper(rpm.report_name)  and t2.product_id=rpm.product_id  and t1.role_id in (select role_id from user_role_Details t3, user_master t4  where t3.user_id = t4.user_id  and t4.emp_code = '" + request.UserID + "') and rpm.status=1 order by t1.function_id";
                query = "select distinct t1.function_id,t2.function_name,t2.ROUTER_LINK,t2.HREF,t2.HAS_SUB_MENU,t2.PARENT_ID,t2.ICON,rpm.*  from lms_los.role_function_details t1, lms_los.function_master t2,lms_los.tbl_report_master rpm where t1.function_id = t2.function_id  and t2.product_id = " + request.ProductID + "  and upper(t2.function_name)=upper(rpm.report_name)  and t2.product_id=rpm.product_id  and t1.role_id in (select role_id from lms_los.user_role_Details t3, lms_los.user_master t4  where t3.user_id = t4.user_id  and t4.emp_code = '" + request.UserID + "') and rpm.status=1 order by t1.function_id";

                result = objDbConnectionHandler.GetRecords<GetReportProperties1>(query, DbConnectionHandler.SQLMode.Query, null);
                if (result.Count > 0)
                {
                    response.resultset = result;
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";

                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }
                return response;

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message;
                return response;
            }

        }
    }
}
