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
    
    public class OverSightManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public GetDashboardDetailsResponse GetDashboardDetails(GetDashboardDetailsRequest request)
        {
            GetDashboardDetailsResponse response = new GetDashboardDetailsResponse();
            List<string> _CMD = new List<string>();
            string id = "";
            try
            {
                if (request.flag == 1)//Disbursed
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case pl.verify_status when 1 then 'Verified' " +
                        "else 'Not Verified' end verifystatus from lms_los.vw_getoversightdtls k left join lms_los.pl_oversight_dtl pl on k.loan_id = pl.loan_id  where to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%'";
                }
                else if (request.flag == 2)//Verify By NCH
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case when ll.verify_status=0 then 'Not Verified' when ll.verify_status=2 then 'SendBack' when ll.verify_status=3 then 'Pending' else 'Verified' end verifystatus from lms_los.vw_getoversightdtls k," +
                        " lms_los.pl_oversight_dtl ll where  to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%' and k.loan_id = ll.loan_id and ll.assign_status = 1";
                }
                else if (request.flag == 3)//Query By NCH
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case when ll.verify_status=0 then 'Not Verified' when ll.verify_status=2 then 'SendBack' when ll.verify_status=3 then 'Pending' else 'Verified' end verifystatus from lms_los.vw_getoversightdtls k," +
                         " lms_los.pl_oversight_dtl ll where  to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%' and k.loan_id = ll.loan_id and ll.assign_status = 1 and ll.verify_date is not null and ll.verify_status=2";
                }
                else if (request.flag == 4)//Verify By NOH
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case when ll.verify_status=0 then 'Not Verified' when ll.verify_status=2 then 'SendBack' when ll.verify_status=3 then 'Pending' else 'Verified' end verifystatus from lms_los.vw_getoversightdtls k," +
                        " lms_los.pl_oversight_dtl ll where  to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%' and k.loan_id = ll.loan_id and ll.assign_status = 2";
                }
                else if (request.flag == 5)//Query By NOH
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case when ll.verify_status=0 then 'Not Verified' when ll.verify_status=2 then 'SendBack' when ll.verify_status=3 then 'Pending' else 'Verified' end verifystatus from lms_los.vw_getoversightdtls k," +
                         " lms_los.pl_oversight_dtl ll where  to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%' and k.loan_id = ll.loan_id and ll.assign_status = 2 and ll.verify_date is not null and ll.verify_status=2";
                }
                else if (request.flag == 6)//Document Pending
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case when ll.verify_status=0 then 'Not Verified' when ll.verify_status=2 then 'SendBack' when ll.verify_status=3 then 'Pending' else 'Verified' end verifystatus from lms_los.vw_getoversightdtls k," +
                         " lms_los.pl_oversight_dtl ll where  to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%' and k.loan_id = ll.loan_id and  ll.verify_date is null and ll.verify_status=3";
                }
                else if (request.flag == 7)//TL
                {
                    id = "select k.loan_id,k.application_id,k.customer_name,k.loan_date,k.branch_name,k.loan_amount,case when ll.verify_status=0 then 'Not Verified' when ll.verify_status=2 then 'SendBack' when ll.verify_status=3 then 'Pending' else 'Verified' end verifystatus from lms_los.vw_getoversightdtls k," +
                         " lms_los.pl_oversight_dtl ll where  to_char(k.loan_date, 'mm-yyyy') like '" + request.FromDate + "%' and k.loan_id = ll.loan_id and  ll.verify_date is null and ll.verify_status=2";
                }
                List<GetDashboardDetailsProperties> List = objDbConnectionHandler.GetRecords<GetDashboardDetailsProperties>(id, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    response.DataList = List;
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
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;

        }

        public GetDashboardDetailsByLoanNoResponse GetDashboardDetailsByLoanNo(GetDashboardDetailsByLoanNoRequest request)
        {
            GetDashboardDetailsByLoanNoResponse response = new GetDashboardDetailsByLoanNoResponse();
            List<string> _CMD = new List<string>();
            string query = "";
            string query1 = "";
            string query2 = "";
            try
            {
                //query = "select k.* from vw_getoversightdtls k where k.loan_id='" + request.loanno + "'";
                query = "select k.*,case when ll.verify_status = 0 then 'Not Verified' when ll.verify_status = 2 then 'SendBack' when ll.verify_status = 3 then 'Pending' " +
                    " when ll.verify_status = 1 then 'Verified' else 'Not Verified' end verifystatus from lms_los.vw_getoversightdtls k left join lms_los.pl_oversight_dtl ll on k.loan_id = ll.loan_id  where k.loan_id = '" + request.loanno +"'";
                query1 = "select t.* from lms_los.VW_GETOVERSIGHTDOCDTLS t where t.loanid='" + request.loanno + "'";
                query2 = "select t.* from lms_los.VW_GETOVERSIGHTDOCDTLSHIS t where t.loanid='" + request.loanno + "'";

                List<GetDashboardDetailsByLoanNoProperties> List = objDbConnectionHandler.GetRecords<GetDashboardDetailsByLoanNoProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                List<GetDocumentDetailsByLoanNoProperties> List1 = objDbConnectionHandler.GetRecords<GetDocumentDetailsByLoanNoProperties>(query1, DbConnectionHandler.SQLMode.Query, null);
                List<GetDocumentDetailsHistoryProperties> List2 = objDbConnectionHandler.GetRecords<GetDocumentDetailsHistoryProperties>(query2, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    response.DataList = List;
                    if (List1.Count() > 0)
                    {
                        response.DocList = List1;
                    }
                    if (List2.Count() > 0)
                    {
                        response.DocListhis = List2;
                    }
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
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;

        }
        public OverSightResponse UpdateOverSightVerifyDtls(UpdateOverSightVerifyDtlsRequest request)
        {
            OverSightResponse response = new OverSightResponse();
            List<string> _CMD = new List<string>();
            int count = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.PL_OVERSIGHT_DTL v where v.loan_id='" + request.loanno + "'", DbConnectionHandler.SQLMode.Query, null);
            if (count > 0)
            {
                _CMD.Add("update lms_los.PL_OVERSIGHT_DTL set VERIFY_REMARKS='" + request.remarks + "',VERIFY_STATUS='" + request.verifystatus + "',verify_by='" + request.verifyby + "',verify_date=sysdate  where loan_id='" + request.loanno + "'");
                _CMD.Add("insert into lms_los.PL_OVERSIGHT_VERIFY_DTL(loan_id,verify_status,verify_date,verify_by,verify_remarks) values ('"+ request.loanno +"','"+ request.verifystatus+"',sysdate,'"+ request.verifyby +"','"+ request.remarks +"')");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            else
            {
                int id = objDbConnectionHandler.ExecuteScalar<int>("select b.id from lms_los.OVERSIGHT_ASSIGN_DTLS b where b.role_id in (select c.role_id from lms_los.PL_EMPLOYEE_LOGIN c where c.emp_code='" + request.verifyby +"')", DbConnectionHandler.SQLMode.Query, null);
                string query = "insert into lms_los.PL_OVERSIGHT_DTL(LOAN_ID,PRODUCT_ID,FIRM_ID,BRANCH_ID,APPLICATION_ID,LOAN_DATE,ENTERED_DATE,CUSTOMER_ID,CUSTOMER_NAME,SCHEME_ID,LOAN_AMOUNT,TENURE,INTEREST_RATE,LOAN_STATUS,DISBURSED_AMOUNT,ASSIGN_STATUS,VERIFY_STATUS,VERIFY_DATE,VERIFY_BY,Verify_Remarks,NON_ASSIGNED)" +
                    "select '"+ request.loanno + "',k.product_id,k.firm_id,k.branch_id,k.application_id,k.loan_date,sysdate,k.customer_id,k.customer_name,k.scheme_id,k.loan_amount,k.tenure,k.interest_rate,k.loan_status,k.disbursed_amount,'" + id +"','"+ request.verifystatus +"',sysdate,'"+ request.verifyby +"','"+ request.remarks +"',1 from mana0809.pl_loan_master k where k.loan_id='"+ request.loanno +"'";
                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            return response;
        }
        public OverSightResponse UpdateOverSightDocuments(UpdateOverSightDocumentsRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DynamicParameters dynamicParameters = new DynamicParameters();
            DynamicParameters dynamicParameters1 = new DynamicParameters();
            DynamicParameters dynamicParameters3 = new DynamicParameters();
            DynamicParameters dynamicParameters4 = new DynamicParameters();
            DynamicParameters dynamicParameters5 = new DynamicParameters();

            DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList3 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList4 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList5 = new DynamicParameters[1];

            byte[] Data = null;

            OverSightResponse Response = new OverSightResponse();
            try
            {
                List<string> _CMD = new List<string>();
                List<string> _CMD1 = new List<string>();
                List<string> _CMD2 = new List<string>();
                List<string> _CMD4 = new List<string>();
                List<string> _CMD5 = new List<string>();
                List<string> _CMD6 = new List<string>();
                _CMD.Clear();
                _CMD1.Clear();
                _CMD2.Clear();
                _CMD4.Clear();
                _CMD5.Clear();
                _CMD6.Clear();


                int custcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.karza_KYC_DETAILS v where v.cust_id='" + Request.CustomerID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (custcnt > 0)
                {
                    // string query = "update lms_los.karza_KYC_DETAILS set REMARKS='" + Request.Remarks + "',status_id='" + Request.Status_id + "',verified_by='" + Request.EnterBy + "',verified_date=sysdate where cust_id='" + Request.CustomerID + "'";
                    int slno = objDbConnectionHandler.GetRecord<int>("select nvl(max(slno),0)+1 from lms_los.karza_KYC_DETAILS_HIS v where v.cust_id='"+ Request.CustomerID +"'", DbConnectionHandler.SQLMode.Query, null);
                    
                    _CMD.Add("insert into lms_los.karza_KYC_DETAILS_HIS select v.*,'"+ slno +"' from lms_los.karza_KYC_DETAILS v where v.cust_id='" + Request.CustomerID + "'");                    
                    _CMD.Add("update lms_los.karza_KYC_DETAILS set status_id='" + Request.Status_id + "',verified_by='" + Request.EnterBy + "',verified_date=sysdate,oversight_update=1 where cust_id='" + Request.CustomerID + "'");
                    _CMD.Add("update lms_los.pl_oversight_dtl set verify_status=1,doc_updatedby='" + Request.EnterBy + "' where loan_id='" + Request.LoanID + "'");

                    if (!string.IsNullOrEmpty(Request.PANPhoto))
                    {
                        // dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
                        _CMD.Add("update lms_los.karza_KYC_DETAILS set pan_photo='"+ Request.PANPhoto + "' where cust_id='" + Request.CustomerID + "'");
                    }
                    if (!string.IsNullOrEmpty(Request.AadharPhotoFront))
                    {
                        // dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhotoFront), DbType.Binary, ParameterDirection.Input);
                        _CMD.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_BOTTOM='" + Request.AadharPhotoFront + "' where cust_id='" + Request.CustomerID + "'");
                    }
                    if (!string.IsNullOrEmpty(Request.AadharPhotoBack))
                    {
                       // dynamicParameters4.Add("aadhar3", Convert.FromBase64String(Request.AadharPhotoBack), DbType.Binary, ParameterDirection.Input);
                        _CMD.Add("update lms_los.karza_KYC_DETAILS set AADHAR_BACK='" + Request.AadharPhotoBack + "' where cust_id='" + Request.CustomerID + "'");
                    }
                    if (!string.IsNullOrEmpty(Request.CustomerPhoto))
                    {
                        dynamicParameters5.Add("custphoto", Convert.FromBase64String(Request.CustomerPhoto), DbType.Binary, ParameterDirection.Input);
                        _CMD6.Add("update lms_los.karza_KYC_DETAILS set cust_photo=:custphoto where cust_id='" + Request.CustomerID + "'");
                    }


                   // dynamicParameterList1[0] = dynamicParameters1;
                   // dynamicParameterList3[0] = dynamicParameters3;
                   // dynamicParameterList4[0] = dynamicParameters4;
                    dynamicParameterList5[0] = dynamicParameters5;

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                           
                    if (result > 0)
                    {

                        //objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);                        
                       // objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
                       // objDbConnectionHandler.ExecuteNonQuery(_CMD5.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList4);
                        objDbConnectionHandler.ExecuteNonQuery(_CMD6.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList5);

                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }


                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Updation Failed";
                        Response.status.flag = ProcessStatus.failed;

                    }

                }
                else
                {

                    Response.status.message = "Customer Not Found";
                    Response.status.code = APIStatus.failed;
                    Response.status.flag = ProcessStatus.failed;

                }

                //}

                //  return Response;

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
        //public OverSightResponse UpdateOverSightDocuments(UpdateOverSightDocumentsRequest Request)
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    DynamicParameters dynamicParameters = new DynamicParameters();
        //    DynamicParameters dynamicParameters1 = new DynamicParameters();       
        //    DynamicParameters dynamicParameters3 = new DynamicParameters();
        //    DynamicParameters dynamicParameters4 = new DynamicParameters();
        //    DynamicParameters dynamicParameters5 = new DynamicParameters();

        //    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList3 = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList4 = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList5 = new DynamicParameters[1];

        //    byte[] Data = null;

        //    OverSightResponse Response = new OverSightResponse();
        //    try
        //    {
        //        List<string> _CMD = new List<string>();
        //        List<string> _CMD1 = new List<string>();
        //        List<string> _CMD2 = new List<string>();              
        //        List<string> _CMD4 = new List<string>();
        //        List<string> _CMD5 = new List<string>();
        //        List<string> _CMD6 = new List<string>();
        //        _CMD.Clear();
        //        _CMD1.Clear();
        //        _CMD2.Clear();               
        //        _CMD4.Clear();
        //        _CMD5.Clear();
        //        _CMD6.Clear();


        //        int custcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.karza_KYC_DETAILS v where v.cust_id='" + Request.CustomerID + "'", DbConnectionHandler.SQLMode.Query, null);

        //        if (custcnt > 0)
        //        {
        //            // string query = "update lms_los.karza_KYC_DETAILS set REMARKS='" + Request.Remarks + "',status_id='" + Request.Status_id + "',verified_by='" + Request.EnterBy + "',verified_date=sysdate where cust_id='" + Request.CustomerID + "'";
        //            _CMD.Add("insert into lms_los.karza_KYC_DETAILS_HIS select * from lms_los.karza_KYC_DETAILS where cust_id='" + Request.CustomerID + "'");
        //            _CMD.Add("update lms_los.karza_KYC_DETAILS set status_id='" + Request.Status_id + "',verified_by='" + Request.EnterBy + "',verified_date=sysdate,oversight_update=1 where cust_id='" + Request.CustomerID + "'");
        //            _CMD.Add("update lms_los.pl_oversight_dtl set verify_status=1,doc_updatedby='"+ Request.EnterBy +"' where loan_id='" + Request.LoanID + "'");

        //            if (!string.IsNullOrEmpty(Request.PANPhoto))
        //            {
        //                dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
        //                _CMD2.Add("update lms_los.karza_KYC_DETAILS set pan_photo=:pan where cust_id='" + Request.CustomerID + "'");
        //            }                  
        //            if (!string.IsNullOrEmpty(Request.AadharPhotoFront))
        //            {
        //                dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhotoFront), DbType.Binary, ParameterDirection.Input);
        //                _CMD4.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_BOTTOM=:aadhar2 where cust_id='" + Request.CustomerID + "'");
        //            }
        //            if (!string.IsNullOrEmpty(Request.AadharPhotoBack))
        //            {
        //                dynamicParameters4.Add("aadhar3", Convert.FromBase64String(Request.AadharPhotoBack), DbType.Binary, ParameterDirection.Input);
        //                _CMD5.Add("update lms_los.karza_KYC_DETAILS set AADHAR_BACK=:aadhar3 where cust_id='" + Request.CustomerID + "'");
        //            }
        //            if (!string.IsNullOrEmpty(Request.CustomerPhoto))
        //            {
        //                dynamicParameters5.Add("custphoto", Convert.FromBase64String(Request.CustomerPhoto), DbType.Binary, ParameterDirection.Input);
        //                _CMD6.Add("update lms_los.karza_KYC_DETAILS set cust_photo=:custphoto where cust_id='" + Request.CustomerID + "'");
        //            }


        //            dynamicParameterList1[0] = dynamicParameters1;                  
        //            dynamicParameterList3[0] = dynamicParameters3;
        //            dynamicParameterList4[0] = dynamicParameters4;
        //            dynamicParameterList5[0] = dynamicParameters5;

        //            int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //            //int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);                    
        //            if (result > 0)                    {

        //                objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);
        //               // objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD5.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList4);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD6.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList5);

        //                Response.status.code = APIStatus.success;
        //                Response.status.message = "Success";
        //                Response.status.flag = ProcessStatus.success;
        //            }


        //            else
        //            {
        //                Response.status.code = APIStatus.failed;
        //                Response.status.message = "Updation Failed";
        //                Response.status.flag = ProcessStatus.failed;

        //            }

        //        }
        //        else
        //        {

        //            Response.status.message = "Customer Not Found";
        //            Response.status.code = APIStatus.failed;
        //            Response.status.flag = ProcessStatus.failed;

        //        }

        //        //}

        //      //  return Response;

        //    }

        //    catch (Exception ex)
        //    {
        //        Response.status.flag = ProcessStatus.failed;
        //        Response.status.code = APIStatus.exception;
        //        Response.status.message = ex.Message;
        //    }
        //    return Response;
        //}
    }
}
