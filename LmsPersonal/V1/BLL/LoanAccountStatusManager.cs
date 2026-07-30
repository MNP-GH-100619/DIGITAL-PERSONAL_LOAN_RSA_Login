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
    public class LoanAccountStatusManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public LoanAccountStatusResponse AddLoanStatus(LoanAccountStatusRequest request)
        {
            LoanAccountStatusResponse response = new LoanAccountStatusResponse();
            List<string> CMD = new List<string>();
            List<string> CMD1 = new List<string>();
            DynamicParameters dynamicParameters1 = new DynamicParameters();
           // DynamicParameters dynamicParameters2 = new DynamicParameters();
            DynamicParameters[] dynamicParameterList2 = new DynamicParameters[2];
            byte[] Data = null;
            byte[] Data1 = null;
            try
            {
                string query = "select count(*) from lms_los.tbl_loan_accountstatus t where t.loanId='" + request.loanId + "'";
                int Count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Count > 0)
                {


                    response.status.message = "Already Added!";

                }
                else
                {
                    if (!string.IsNullOrEmpty(request.legalCertificate) || !string.IsNullOrEmpty(request.deathCertificate))
                    {
                        CMD.Add("insert into lms_los.tbl_loan_accountstatus(loanId,CustomerId,customer_name,deathDate,loanAmount,SettlementAmount,RequestDate,RequestedEmpCode,NomineeName,AccountStatus,Status)values('" + request.loanId + "','" + request.CustomerId + "','" + request.customer_name + "',to_date('" + request.deathDate + "','dd-mm-yyyy')," + request.loanAmount + "," + request.SettlementAmount + ",to_date('" + request.RequestDate + "','dd-mm-yyyy'),'" + request.RequestedEmpCode + "','" + request.NomineeName + "','" + request.AccountStatus + "',"+request.Status+")");
                        try
                        {
                            Data = Convert.FromBase64String(request.deathCertificate);
                            dynamicParameters1.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                            Data1 = Convert.FromBase64String(request.legalCertificate);
                            dynamicParameters1.Add("data1", Data1, DbType.Binary, ParameterDirection.Input);





                        }
                        catch (Exception e)
                        {
                            response.status.code = APIStatus.invalidParameterValue;
                            response.status.message = "Please provide a valid document";
                            response.status.flag = ProcessStatus.success;
                            return response;
                        }
                        CMD1.Add("update lms_los.tbl_loan_accountstatus set  deathCertificate=:data  where loanId='" + request.loanId + "'");
                        CMD1.Add("update lms_los.tbl_loan_accountstatus set  legalCertificate=:data1 where loanId='" + request.loanId + "'");
                        dynamicParameterList2[0] = dynamicParameters1;
                        dynamicParameterList2[1] = dynamicParameters1;
                        int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {
                            
                            
                                int result2 = objDbConnectionHandler.ExecuteNonQuery(CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                                //int result2 = dbConnectionHandler.ExecuteNonQuery(null,upParam);
                                if (result2 > 0)
                                {
                                    response.status.code = APIStatus.success;
                                    response.status.message = "Success";
                                    response.Message = "Success";
                                    response.status.flag = ProcessStatus.success;
                                }
                                else
                                {


                                    response.status.code = APIStatus.failed;
                                    response.status.message = "failed to upload";
                                    response.Message = "failed";
                                    response.status.flag = ProcessStatus.failed;
                                }
                            
                        }
                        else
                        {
                            response.status.code = APIStatus.failed;
                            response.status.message = "Failed";
                            response.Message = "Failed";
                            response.status.flag = ProcessStatus.failed;
                        }
                    }




                    else
                    {
                       
                        response.status.code = APIStatus.failed;
                        response.status.message = "Failed";
                        response.Message = "Please Provide the documents for upload";
                        response.status.flag = ProcessStatus.failed;

                    }


                }

            }
            catch (Exception e)
            {
                string query2 = "delete from lms_los.tbl_loan_accountstatus t where t.loanId='" + request.loanId + "'";
                int result3 = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                response.status.code = APIStatus.invalidParameterValue;
                response.status.message = "Please provide a valid document";
                response.status.flag = ProcessStatus.success;
                return response;
            }



            return response;
        }
        public ApprovalResponse addapprovaldata(ApprovalRequest Request)
        {
            ApprovalResponse response = new ApprovalResponse();
            if (Request.Status == 2)
            {
                string query = "update lms_los.TBL_LOAN_ACCOUNTSTATUS t set t.APPROVEREMPCODE='" + Request.APPROVEREMPCODE + "',t.APPROVALDATE=to_date('" + Request.APPROVALDATE + "','dd/mm/yyyy'),t.ACCOUNTSTATUS='" + Request.AccountStatus + "',t.STATUS="+Request.Status+" where t.LOANID='" + Request.loanId + "'";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.Message = "Approved Successfully";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.Message = "Failed to Approve";
                    response.status.flag = ProcessStatus.failed;

                }
            }
            else if(Request.Status==0)
            {
                string query = "update lms_los.TBL_LOAN_ACCOUNTSTATUS t set t.APPROVEREMPCODE='" + Request.APPROVEREMPCODE + "',t.APPROVALDATE=to_date('" + Request.APPROVALDATE + "','dd/mm/yyyy'),t.ACCOUNTSTATUS='" + Request.AccountStatus + "',t.STATUS=" + Request.Status + "  where t.LOANID='" + Request.loanId + "'";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.Message = "Rejected Successfully";
                    response.status.flag = ProcessStatus.success;

                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.Message = "Failed";
                    response.status.flag = ProcessStatus.failed;

                }

            }

            return response;

        }
        public GetRequestDataResponse getdata(GetRequestDataRequest Request)
        {
            GetRequestDataResponse response = new GetRequestDataResponse();
          //  List<LoanAccountStatusPropertes> schemadata = new List<LoanAccountStatusPropertes>();
            string query = "select t.loanid,t.customerid,t.customer_name,t.deathdate,t.deathcertificate,t.legalcertificate,t.loanamount,t.settlementamount,t.requestdate,t.requestedempcode,t.nomineename,t.accountstatus from lms_los.TBL_LOAN_ACCOUNTSTATUS t where t.status=1 and t.requestdate between to_date('" + Request.FromDATE + "','dd/mm/yyyy') and to_date('" + Request.TODate + "','dd/mm/yyyy')";

            response.loanlist = objDbConnectionHandler.GetRecords<LoanAccountStatusPropertes>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
            if (response.loanlist!=null)
            {
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.Message = "Success";
                response.status.flag = ProcessStatus.success;

            }
            else
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.Message = "No Data Found";
                response.status.flag = ProcessStatus.failed;

            }

            return response;

        }
        public GetDashBoardDataResponse getdatas(GetDashBoardRequest Request)
        {
            GetDashBoardDataResponse response = new GetDashBoardDataResponse();
            //  List<LoanAccountStatusPropertes> schemadata = new List<LoanAccountStatusPropertes>();
            string query = "select * from lms_los.TBL_LOAN_ACCOUNTSTATUS t where t.requestdate between to_date('" + Request.FromDATE+"','dd/mm/yyyy') and to_date('"+Request.TODate+"','dd/mm/yyyy')";

            response.dashboardlist = objDbConnectionHandler.GetRecords<DashBoardPropertes>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
            if (response.dashboardlist.Count>0)
            {
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.Message = "Success";
                response.status.flag = ProcessStatus.success;

            }
            else
            {
                response.status.code = APIStatus.failed;
                response.status.message = "Failed";
                response.Message = "No Data Found";
                response.status.flag = ProcessStatus.failed;

            }

            return response;

        }
    }
}
