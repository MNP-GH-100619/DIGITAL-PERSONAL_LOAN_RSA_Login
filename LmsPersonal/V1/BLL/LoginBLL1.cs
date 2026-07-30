using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class LoginBLL1
    {
        AppConfiguration appconfig = new AppConfiguration();

        public LoginuserdetailsResponse1 GetUseridLoginDetails1(LoginUserDetailsRequest1 request)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            LoginuserdetailsResponse1 response = new LoginuserdetailsResponse1();
            List<FirmMasterProperties1> firmdtlList = new List<FirmMasterProperties1>();
            List<ProductMasterProperties1> proddtlList = new List<ProductMasterProperties1>();
            List<ReportDetails1Properties> rptdtlList = new List<ReportDetails1Properties>();
            try
            {
                int flag = request.flag;
                if (flag == 1)//firm
                {
                    string qry = "select f.* from firm_master f, user_master u where f.firm_id = u.firm_id and f.status = 1 and u.emp_code = '" + request.employeeID + "' order by f.firm_id";
                    firmdtlList = objDbConnectionHandler.GetRecords<FirmMasterProperties1>(qry, DbConnectionHandler.SQLMode.Query, null);
                }
                else if (flag == 2)//product
                {
                    string qry1 = "select p.PRODUCT_ID, p.PRODUCT_NAME from product_master p,user_master u where (p.status_id = 1 or p.status_id = 3) and p.firm_ID = " + request.firmID + " and p.product_id=u.product_id  and u.emp_code='" + request.employeeID + "' order by p.PRODUCT_NAME";
                    proddtlList = objDbConnectionHandler.GetRecords<ProductMasterProperties1>(qry1, DbConnectionHandler.SQLMode.Query, null);
                }
                else
                {
                    string qry2 = "select r.* from TBL_REPORT_MASTER r,user_master u where r.status = 1 and r.product_id = '" + request.productID + "'  and u.product_id=r.product_id and u.firm_id=r.firm_id  and u.emp_code='" + request.employeeID + "' order by r.report_name";
                    rptdtlList = objDbConnectionHandler.GetRecords<ReportDetails1Properties>(qry2, DbConnectionHandler.SQLMode.Query, null);
                }
                if (firmdtlList.Count() > 0 || proddtlList.Count() > 0 || rptdtlList.Count() > 0)
                {
                    response.firmList = firmdtlList;
                    response.productList = proddtlList;
                    response.reportList = rptdtlList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                }


            }
            catch (Exception e)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = e.Message;
            }

            return response;
        }
    }
}
