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
using LmsPersonal.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
namespace LmsPersonal.V1.BLL
{
    public class CAMReportManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public CAMReportResponse getCAMReport(CAMReportRequest Request)
        {
            CAMReportResponse response = new CAMReportResponse();           
            try
            {

                string query =  "select * from lms_los.vw_camapplicationdtls k where k.loan_id='"+ Request.LoanId +"'";
                string query1 = "select * from lms_los.vw_camloandtls k where k.loan_id='" + Request.LoanId + "'";
                string query2 = "select * from lms_los.vw_cambankdtls k where k.loan_id='" + Request.LoanId + "'";
                string query3 = "select * from lms_los.vw_camidentitydtls k where k.loan_id='" + Request.LoanId + "'";
                string query4 = "select * from lms_los.vw_camnomineedtls k where k.loan_id='" + Request.LoanId + "'";
                string query5 = "select * from lms_los.vw_camemploymentdtls k where k.loan_id='" + Request.LoanId + "'";
                string query6 = "select * from lms_los.vw_camincomedtls k where k.loan_id='" + Request.LoanId + "'";
                string query7 = "select * from lms_los.vw_camaddressdtls k where k.loan_id='" + Request.LoanId + "'";
                string query8 = "select * from lms_los.vw_camkycidentitydtls k where k.loan_id='" + Request.LoanId + "'";
                string query9 = "select * from lms_los.vw_camkycaddressdtls k where k.loan_id='" + Request.LoanId + "'";


                response.applicationList = dbConnectionHandler.GetRecords<CAMApplicationProperties>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.loanList = dbConnectionHandler.GetRecords<CAMLoanProperties>(query1, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.bankList = dbConnectionHandler.GetRecords<CAMBankProperties>(query2, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.kycList = dbConnectionHandler.GetRecords<CAMIdentityProperties>(query3, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.nomineeList = dbConnectionHandler.GetRecords<CAMNomineeProperties>(query4, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.empList = dbConnectionHandler.GetRecords<CAMEmploymentProperties>(query5, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.incomeList = dbConnectionHandler.GetRecords<CAMIncomeProperties>(query6, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.addressList = dbConnectionHandler.GetRecords<CAMAddressProperties>(query7, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.kycidentityList = dbConnectionHandler.GetRecords<CAMKYCIdentityProperties>(query8, DbConnectionHandler.SQLMode.Query, null).ToList();
                response.kycaddressList = dbConnectionHandler.GetRecords<CAMKYCAddressProperties>(query9, DbConnectionHandler.SQLMode.Query, null).ToList();

                if (response.applicationList.Count > 0|| response.loanList.Count > 0 || response.bankList.Count > 0 || response.kycList.Count > 0 || response.nomineeList.Count > 0 || response.empList.Count > 0 || response.incomeList.Count > 0 || response.addressList.Count > 0 || response.kycidentityList.Count > 0 || response.kycaddressList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            return response;
        }
    }
}
