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
    public class ExternalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        //public ExternalResponse0 KycDtls(ExternalRequest0 Request) //Karza
        //{
        //    objDbConnectionHandler = new DbConnectionHandler();
        //    DynamicParameters dynamicParameters = new DynamicParameters();
        //    DynamicParameters dynamicParameters1 = new DynamicParameters();
        //    DynamicParameters dynamicParameters2 = new DynamicParameters();
        //    DynamicParameters dynamicParameters3 = new DynamicParameters();
        //    DynamicParameters dynamicParameters4 = new DynamicParameters();

        //    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList3 = new DynamicParameters[1];
        //    DynamicParameters[] dynamicParameterList4 = new DynamicParameters[1];

        //    byte[] Data = null;

        //    ExternalResponse0 Response = new ExternalResponse0();
        //    try
        //    {
        //        List<string> _CMD = new List<string>();
        //        List<string> _CMD1 = new List<string>();
        //        List<string> _CMD2 = new List<string>();
        //        List<string> _CMD3 = new List<string>();
        //        List<string> _CMD4 = new List<string>();
        //        List<string> _CMD5 = new List<string>();
        //        _CMD.Clear();
        //        _CMD1.Clear();

        //        _CMD2.Clear();
        //        _CMD3.Clear();
        //        _CMD4.Clear();
        //        _CMD5.Clear();


        //        int custcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.karza_KYC_DETAILS v where v.cust_id='" + Request.CustomerID + "'", DbConnectionHandler.SQLMode.Query, null);
        //        if (custcnt == 0)
        //        {
        //            _CMD.Add("insert into lms_los.karza_KYC_DETAILS(CUST_ID,CUSTOMER_NAME,AADHARNO,District,COUNTRY,LOCALITY,PINCODE,STATE,GENDER,IS_SALARIED,ISSUE_DATE,MOBILE_NO,PANNO,ENTER_DATE)values('" + Request.CustomerID + "','" + Request.CustomerName + "','" + Request.AadharData[0].AadharNo + "','" + Request.AadharData[0].District + "','" + Request.AadharData[0].Country + "','" + Request.AadharData[0].Locality + "','" + Request.AadharData[0].Pincode + "','" + Request.AadharData[0].State + "','" + Request.PanData[0].Gender + "','" + Request.PanData[0].Issalaried + "','" + Request.PanData[0].Issuedate + "','" + Request.PanData[0].Mobileno + "','" + Request.PanData[0].PANNo + "',sysdate)");
        //            //_CMD.Add("insert into lms_los.karza_KYC_DETAILS(CUST_ID,CUSTOMER_NAME,AADHARNO,District,COUNTRY,LOCALITY,PINCODE,STATE,PANNO,ENTER_DATE)values('" + Request.CustomerID + "','" + Request.CustomerName + "','" + Request.AadharData[0].AadharNo + "','" + Request.AadharData[0].District + "','" + Request.AadharData[0].Country + "','" + Request.AadharData[0].Locality + "','" + Request.AadharData[0].Pincode + "','" + Request.AadharData[0].State + "','" + Request.PanData[0].PANNo + "',sysdate)");
        //            if (!string.IsNullOrEmpty(Request.CustomerPhoto))
        //            {
        //                //dynamicParameters.Add("photo", Convert.FromBase64String(Request.CustomerPhoto), DbType.Binary, ParameterDirection.Input);
        //                Data = Convert.FromBase64String(Request.CustomerPhoto);
        //                dynamicParameters.Add("data", Data, DbType.Binary, ParameterDirection.Input);
        //                _CMD1.Add("update lms_los.karza_KYC_DETAILS set cust_photo=: data where cust_id='" + Request.CustomerID + "'");
        //            }
        //            if (!string.IsNullOrEmpty(Request.PANPhoto))
        //            {
        //                dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
        //                _CMD2.Add("update lms_los.karza_KYC_DETAILS set pan_photo=:pan where cust_id='" + Request.CustomerID + "'");
        //            }
        //            if (!string.IsNullOrEmpty(Request.AadharPhoto1))
        //            {
        //                dynamicParameters2.Add("aadhar1", Convert.FromBase64String(Request.AadharPhoto1), DbType.Binary, ParameterDirection.Input);
        //                _CMD3.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_TOP=:aadhar1 where cust_id='" + Request.CustomerID + "'");
        //            }
        //            if (!string.IsNullOrEmpty(Request.AadharPhoto2))
        //            {
        //                dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhoto2), DbType.Binary, ParameterDirection.Input);
        //                _CMD4.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_BOTTOM=:aadhar2 where cust_id='" + Request.CustomerID + "'");
        //            }
        //            if (!string.IsNullOrEmpty(Request.AadharPhoto3))
        //            {
        //                dynamicParameters4.Add("aadhar3", Convert.FromBase64String(Request.AadharPhoto3), DbType.Binary, ParameterDirection.Input);
        //                _CMD5.Add("update lms_los.karza_KYC_DETAILS set AADHAR_BACK=:aadhar3 where cust_id='" + Request.CustomerID + "'");
        //            }

        //            dynamicParameterList[0] = dynamicParameters;
        //            dynamicParameterList1[0] = dynamicParameters1;
        //            dynamicParameterList2[0] = dynamicParameters2;
        //            dynamicParameterList3[0] = dynamicParameters3;
        //            dynamicParameterList4[0] = dynamicParameters4;

        //            int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //            if (result > 0)
        //            {
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
        //                objDbConnectionHandler.ExecuteNonQuery(_CMD5.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList4);


        //                Response.status.code = APIStatus.success;
        //                Response.status.message = "Success";
        //                Response.status.flag = ProcessStatus.success;
        //            }
        //            else
        //            {
        //                Response.status.code = APIStatus.failed;
        //                Response.status.message = "Insertion Failed";
        //                Response.status.flag = ProcessStatus.failed;
        //            }
        //        }
        //        else
        //        {
        //            if (custcnt > 0)
        //            {
        //                string query = "update lms_los.karza_KYC_DETAILS set REMARKS='" + Request.Remarks + "',status_id='" + Request.Status_id + "',verified_by='" + Request.EnterBy + "',verified_date=sysdate where cust_id='" + Request.CustomerID + "'";
        //               // if (result > 0)
        //                    if (!string.IsNullOrEmpty(Request.PANPhoto))
        //                    {
        //                        dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
        //                        _CMD2.Add("update lms_los.karza_KYC_DETAILS set pan_photo=:pan where cust_id='" + Request.CustomerID + "'");
        //                    }
        //                if (!string.IsNullOrEmpty(Request.AadharPhoto1))
        //                {
        //                    dynamicParameters2.Add("aadhar1", Convert.FromBase64String(Request.AadharPhoto1), DbType.Binary, ParameterDirection.Input);
        //                    _CMD3.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_TOP=:aadhar1 where cust_id='" + Request.CustomerID + "'");
        //                }
        //                if (!string.IsNullOrEmpty(Request.AadharPhoto2))
        //                {
        //                    dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhoto2), DbType.Binary, ParameterDirection.Input);
        //                    _CMD4.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_BOTTOM=:aadhar2 where cust_id='" + Request.CustomerID + "'");
        //                }
        //                if (!string.IsNullOrEmpty(Request.AadharPhoto3))
        //                {
        //                    dynamicParameters4.Add("aadhar3", Convert.FromBase64String(Request.AadharPhoto3), DbType.Binary, ParameterDirection.Input);
        //                    _CMD5.Add("update lms_los.karza_KYC_DETAILS set AADHAR_BACK=:aadhar3 where cust_id='" + Request.CustomerID + "'");
        //                }

        //                //dynamicParameterList[0] = dynamicParameters;
        //                dynamicParameterList1[0] = dynamicParameters1;
        //                dynamicParameterList2[0] = dynamicParameters2;
        //                dynamicParameterList3[0] = dynamicParameters3;
        //                dynamicParameterList4[0] = dynamicParameters4;


        //                int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

        //                //int result1 = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
        //                if (result > 0)
        //                {
        //                    //objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
        //                    objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);
        //                    objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
        //                    objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
        //                    objDbConnectionHandler.ExecuteNonQuery(_CMD5.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList4);


        //                    Response.status.code = APIStatus.success;
        //                    Response.status.message = "Success";
        //                    Response.status.flag = ProcessStatus.success;
        //                }


        //            else
        //            {
        //                Response.status.code = APIStatus.failed;
        //                Response.status.message = "Updation Failed";
        //                Response.status.flag = ProcessStatus.failed;

        //            }

        //            }
        //            else
        //            {

        //                Response.status.message = "invalid customer_id";
        //                Response.status.code = APIStatus.failed;
        //                Response.status.flag = ProcessStatus.failed;

        //            }

        //        }

        //        return Response;

        //    }

        //    catch (Exception ex)
        //    {
        //        Response.status.flag = ProcessStatus.failed;
        //        Response.status.code = APIStatus.exception;
        //        Response.status.message = ex.Message;
        //    }
        //    return Response;
        //}

        public ExternalResponse0 KycDtls(ExternalRequest0 Request)  //Signzy
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DynamicParameters dynamicParameters = new DynamicParameters();
            DynamicParameters dynamicParameters1 = new DynamicParameters();
            DynamicParameters dynamicParameters2 = new DynamicParameters();
            DynamicParameters dynamicParameters3 = new DynamicParameters();
            DynamicParameters dynamicParameters4 = new DynamicParameters();

            DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList3 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList4 = new DynamicParameters[1];

            byte[] Data = null;

            ExternalResponse0 Response = new ExternalResponse0();
            try
            {
                List<string> _CMD = new List<string>();
                List<string> _CMD1 = new List<string>();
                List<string> _CMD2 = new List<string>();
                List<string> _CMD3 = new List<string>();
                List<string> _CMD4 = new List<string>();
                List<string> _CMD5 = new List<string>();
                _CMD.Clear();
                _CMD1.Clear();

                _CMD2.Clear();
                _CMD3.Clear();
                _CMD4.Clear();
                _CMD5.Clear();


                int custcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.karza_KYC_DETAILS v where v.cust_id='" + Request.CustomerID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (custcnt == 0)
                {
                    //_CMD.Add("insert into lms_los.karza_KYC_DETAILS(CUST_ID,CUSTOMER_NAME,AADHARNO,District,COUNTRY,LOCALITY,PINCODE,STATE,GENDER,IS_SALARIED,ISSUE_DATE,MOBILE_NO,PANNO,ENTER_DATE)values('" + Request.CustomerID + "','" + Request.CustomerName + "','" + Request.AadharData[0].AadharNo + "','" + Request.AadharData[0].District + "','" + Request.AadharData[0].Country + "','" + Request.AadharData[0].Locality + "','" + Request.AadharData[0].Pincode + "','" + Request.AadharData[0].State + "','" + Request.PanData[0].Gender + "','" + Request.PanData[0].Issalaried + "','" + Request.PanData[0].Issuedate + "','" + Request.PanData[0].Mobileno + "','" + Request.PanData[0].PANNo + "',sysdate)");
                    _CMD.Add("insert into lms_los.karza_KYC_DETAILS(CUST_ID,CUSTOMER_NAME,AADHARNO,District,COUNTRY,LOCALITY,PINCODE,STATE,PANNO,ENTER_DATE,PAN_CUSTOMER_NAME,pan_photo,AADHAR_FRNT_TOP,AADHAR_FRNT_BOTTOM,AADHAR_BACK)values('" + Request.CustomerID + "','" + Request.CustomerName + "','" + Request.AadharData[0].AadharNo + "','" + Request.AadharData[0].District + "','" + Request.AadharData[0].Country + "','" + Request.AadharData[0].Locality + "','" + Request.AadharData[0].Pincode + "','" + Request.AadharData[0].State + "','" + Request.PanData[0].PANNo + "',sysdate,'"+ Request.PanData[0].PANCustomerName + "','" + Request.PANPhoto + "','" + Request.AadharPhoto1 + "','" + Request.AadharPhoto2 + "','" + Request.AadharPhoto3 + "')");
                    if (!string.IsNullOrEmpty(Request.CustomerPhoto))
                    {                       
                        Data = Convert.FromBase64String(Request.CustomerPhoto);
                        dynamicParameters.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                        _CMD1.Add("update lms_los.karza_KYC_DETAILS set cust_photo=: data where cust_id='" + Request.CustomerID + "'");
                    }
                    //if (!string.IsNullOrEmpty(Request.PANPhoto))
                    //{
                    //   // dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
                    //    _CMD2.Add("update lms_los.karza_KYC_DETAILS set pan_photo='"+ Request.PANPhoto + "' where cust_id='" + Request.CustomerID + "'");
                    //}
                    //if (!string.IsNullOrEmpty(Request.AadharPhoto1))
                    //{
                    //   // dynamicParameters2.Add("aadhar1", Convert.FromBase64String(Request.AadharPhoto1), DbType.Binary, ParameterDirection.Input);
                    //    _CMD3.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_TOP='" + Request.AadharPhoto1 + "' where cust_id='" + Request.CustomerID + "'");
                    //}
                    //if (!string.IsNullOrEmpty(Request.AadharPhoto2))
                    //{
                    //    //dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhoto2), DbType.Binary, ParameterDirection.Input);
                    //    _CMD4.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_BOTTOM='" + Request.AadharPhoto2 + "' where cust_id='" + Request.CustomerID + "'");
                    //}
                    //if (!string.IsNullOrEmpty(Request.AadharPhoto3))
                    //{
                    //    //dynamicParameters4.Add("aadhar3", Convert.FromBase64String(Request.AadharPhoto3), DbType.Binary, ParameterDirection.Input);
                    //    _CMD5.Add("update lms_los.karza_KYC_DETAILS set AADHAR_BACK='" + Request.AadharPhoto3 + "' where cust_id='" + Request.CustomerID + "'");
                    //}

                    dynamicParameterList[0] = dynamicParameters;
                    //dynamicParameterList1[0] = dynamicParameters1;
                    //dynamicParameterList2[0] = dynamicParameters2;
                    //dynamicParameterList3[0] = dynamicParameters3;
                    //dynamicParameterList4[0] = dynamicParameters4;

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        //objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);
                        //objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                        //objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
                        //objDbConnectionHandler.ExecuteNonQuery(_CMD5.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList4);


                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Insertion Failed";
                        Response.status.flag = ProcessStatus.failed;
                    }
                }
                else
                {
                    if (custcnt > 0)
                    {
                        string query = "update lms_los.karza_KYC_DETAILS set REMARKS='" + Request.Remarks + "',status_id='" + Request.Status_id + "',verified_by='" + Request.EnterBy + "',verified_date=sysdate where cust_id='" + Request.CustomerID + "'";
                        // if (result > 0)
                        if (!string.IsNullOrEmpty(Request.PANPhoto))
                        {
                           // dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
                            _CMD2.Add("update lms_los.karza_KYC_DETAILS set pan_photo='"+ Request.PANPhoto + "' where cust_id='" + Request.CustomerID + "'");
                        }
                        if (!string.IsNullOrEmpty(Request.AadharPhoto1))
                        {
                            //dynamicParameters2.Add("aadhar1", Convert.FromBase64String(Request.AadharPhoto1), DbType.Binary, ParameterDirection.Input);
                            _CMD2.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_TOP='" + Request.AadharPhoto1 + "' where cust_id='" + Request.CustomerID + "'");
                        }
                        if (!string.IsNullOrEmpty(Request.AadharPhoto2))
                        {
                            //dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhoto2), DbType.Binary, ParameterDirection.Input);
                            _CMD2.Add("update lms_los.karza_KYC_DETAILS set AADHAR_FRNT_BOTTOM='" + Request.AadharPhoto2 + "' where cust_id='" + Request.CustomerID + "'");
                        }
                        if (!string.IsNullOrEmpty(Request.AadharPhoto3))
                        {
                            // dynamicParameters4.Add("aadhar3", Convert.FromBase64String(Request.AadharPhoto3), DbType.Binary, ParameterDirection.Input);
                            _CMD2.Add("update lms_los.karza_KYC_DETAILS set AADHAR_BACK='" + Request.AadharPhoto3 + "' where cust_id='" + Request.CustomerID + "'");
                        }

                        //dynamicParameterList[0] = dynamicParameters;
                        //dynamicParameterList1[0] = dynamicParameters1;
                        //dynamicParameterList2[0] = dynamicParameters2;
                        //dynamicParameterList3[0] = dynamicParameters3;
                        //dynamicParameterList4[0] = dynamicParameters4;


                        int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);

                        //int result1 = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                            //if (_CMD2.Count != 0)
                            //{
                            //objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                            if (Request.Status_id =="1")
                            {
                               
                                string query1 = "update lms_los.PL_LOAN_MASTER t set t.LOAN_STATUS='2' where t.customer_id='" + Request.CustomerID + "'";
                                objDbConnectionHandler.ExecuteNonQuery(query1, DbConnectionHandler.SQLMode.Query, null);
                            }
                            if(Request.Status_id=="2")
                            {
                                string query2 = "insert into lms_los.KARZA_KYC_DETAILS_HIS_NEW select * from lms_los.karza_KYC_DETAILS t where t.cust_id='" + Request.CustomerID + "'";
                                objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                                string query3 = "delete from lms_los.karza_KYC_DETAILS t where t.cust_id='" + Request.CustomerID + "'";
                                objDbConnectionHandler.ExecuteNonQuery(query3, DbConnectionHandler.SQLMode.Query, null);


                            }
                            

                            //objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                            //objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
                            //objDbConnectionHandler.ExecuteNonQuery(_CMD5.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList4);
                            //}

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

                        Response.status.message = "invalid customer_id";
                        Response.status.code = APIStatus.failed;
                        Response.status.flag = ProcessStatus.failed;

                    }

                }

                return Response;

            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
        public ExternalKycResponse GetKycDetailsRequest(KycDetailsrequest req)
        {
            ExternalKycResponse objResponse = new ExternalKycResponse();
            try
            {
                // string query = "select * from lms_los.karza_KYC_DETAILS t where t.status_id in '2' or t.status_id is null and to_date(t.enter_date) >= to_date('" + req.fromdate + "', 'dd-mm-yyyy') and to_date(t.enter_date) <= to_date('" + req.todate + "', 'dd-mm-yyyy')";
                string query = "select * from lms_los.karza_KYC_DETAILS t where  t.status_id is null and to_date(t.enter_date) >= to_date('" + req.fromdate + "', 'dd-mm-yyyy') and to_date(t.enter_date) <= to_date('" + req.todate + "', 'dd-mm-yyyy') and t.UMRN_CODE is not null";
               // string query = "select t.cust_id, t.aadharno, t.panno, t.status_id, t.enter_date, t.verified_by, t.verified_date, t.remarks, case status_id when '1' then 'APPROVED' when '2' then 'REJECTED' end status from lms_los.karza_KYC_DETAILS t where t.status_id = 1 and to_date(t.verified_date) >= to_date('1-11-2023', 'dd-mm-yyyy') and to_date(t.verified_date) <= to_date('3-11-2023', 'dd-mm-yyyy') union all select n.cust_id, n.aadharno, n.panno, n.status_id, n.enter_date, n.verified_by, n.verified_date, n.remarks, case status_id when '1' then 'APPROVED' when '2' then 'REJECTED' end status from lms_los.KARZA_KYC_DETAILS_HIS_NEW n where status_id = "+ and to_date(n.verified_date) >= to_date('1-11-2023', 'dd-mm-yyyy') and to_date(n.verified_date) <= to_date('3-11-2023', 'dd-mm-yyyy')";
                List<ExternalProperties> List = objDbConnectionHandler.GetRecords<ExternalProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    objResponse.ExternalDetails = List;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No record found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = Convert.ToString(ex);
                objResponse.status.flag = ProcessStatus.failed;
            }
            return objResponse;
        }
    
    public ExternalKycImageResponse GetKycImageDetailsRequest(kycimagerequest req)
    {
        ExternalKycImageResponse objResponse = new ExternalKycImageResponse();
        try
        {
            string query = "select k.CUST_PHOTO, k.PAN_PHOTO, k.AADHAR_FRNT_TOP, k.AADHAR_FRNT_BOTTOM, k.AADHAR_BACK from lms_los.karza_KYC_DETAILS k where k.CUST_ID = '"+req.customer_id+"' union all select e.CUST_PHOTO, e.PAN_PHOTO, e.AADHAR_FRNT_TOP, e.AADHAR_FRNT_BOTTOM, e.AADHAR_BACK from lms_los.KARZA_KYC_DETAILS_HIS_NEW e where e.CUST_ID = '"+req.customer_id+"'";
            List<ExternalImageProperties> List = objDbConnectionHandler.GetRecords<ExternalImageProperties>(query, DbConnectionHandler.SQLMode.Query, null);
            if (List.Count() > 0)
            {
                objResponse.ExternalImageDetails = List;
                objResponse.status.code = APIStatus.success;
                objResponse.status.message = "Success";
                objResponse.status.flag = ProcessStatus.success;
            }
            else
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = "No record found";
                objResponse.status.flag = ProcessStatus.failed;
            }
        }
        catch (Exception ex)
        {
            objResponse.status.code = APIStatus.failed;
            objResponse.status.message = Convert.ToString(ex);
            objResponse.status.flag = ProcessStatus.failed;
        }
        return objResponse;
    }
        public ExternalKycReportResponse GetUpdatedKycDetails(UpdatedKycDetailsrequest req)
        {
            ExternalKycReportResponse objResponse = new ExternalKycReportResponse();
            try
            {
                string query = "select t.cust_id, t.aadharno, t.panno, t.status_id, t.enter_date, t.verified_by, t.verified_date, t.remarks, case status_id when '1' then 'APPROVED' when '2' then 'REJECTED' end status from lms_los.karza_KYC_DETAILS t where t.status_id = "+req.Status+" and to_date(t.verified_date) >= to_date('"+req.fromdate+"', 'dd-mm-yyyy') and to_date(t.verified_date) <= to_date('"+req.todate+"', 'dd-mm-yyyy') union all select n.cust_id, n.aadharno, n.panno, n.status_id, n.enter_date, n.verified_by, n.verified_date, n.remarks, case status_id when '1' then 'APPROVED' when '2' then 'REJECTED' end status from lms_los.KARZA_KYC_DETAILS_HIS_NEW n where status_id = "+req.Status+" and to_date(n.verified_date) >= to_date('"+req.fromdate+"', 'dd-mm-yyyy') and to_date(n.verified_date) <= to_date('"+req.todate+"', 'dd-mm-yyyy')";
                List<ExternalReportProperties> List = objDbConnectionHandler.GetRecords<ExternalReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    objResponse.ExternalReport = List;
                    objResponse.status.code = APIStatus.success;
                    objResponse.status.message = "Success";
                    objResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    objResponse.status.code = APIStatus.failed;
                    objResponse.status.message = "No record found";
                    objResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                objResponse.status.code = APIStatus.failed;
                objResponse.status.message = Convert.ToString(ex);
                objResponse.status.flag = ProcessStatus.failed;
            }
            return objResponse;
        }
        //public ExternalKycReportResponsereject GetUpdatedKycDetailsforreject(UpdatedKycDetailsrequestforreject req)
        //{
        //    ExternalKycReportResponsereject objResponse = new ExternalKycReportResponsereject();
        //    try
        //    {
        //        string query = "select t.cust_id, t.aadharno, t.panno, t.status_id, t.enter_date, t.verified_by, t.verified_date, t.remarks, t.CUST_PHOTO, t.PAN_PHOTO, t.AADHAR_FRNT_TOP, t.AADHAR_FRNT_BOTTOM, t.AADHAR_BACK, 'REJECTED' status from lms_los.KARZA_KYC_DETAILS_HIS_NEW t where to_date(t.verified_date) >= to_date('"+req.fromdate+"', 'dd-mm-yyyy') and to_date(t.verified_date) <= to_date('"+req.todate+"', 'dd-mm-yyyy')";
        //        List<ExternalReportPropertiesReject> List = objDbConnectionHandler.GetRecords<ExternalReportPropertiesReject>(query, DbConnectionHandler.SQLMode.Query, null);
        //        if (List.Count() > 0)
        //        {
        //            objResponse.ExternalReport = List;
        //            objResponse.status.code = APIStatus.success;
        //            objResponse.status.message = "Success";
        //            objResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            objResponse.status.code = APIStatus.failed;
        //            objResponse.status.message = "No record found";
        //            objResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        objResponse.status.code = APIStatus.failed;
        //        objResponse.status.message = Convert.ToString(ex);
        //        objResponse.status.flag = ProcessStatus.failed;
        //    }
        //    return objResponse;
        //}
        //public ExternalKycImageResponse GetKycImageDetailsRequestForReject(kycimagerequest req)
        //{
        //    ExternalKycImageResponse objResponse = new ExternalKycImageResponse();
        //    try
        //    {
        //        string query = "select t.cust_id, t.aadharno, t.panno, t.status_id, t.enter_date, t.verified_by, t.verified_date, t.remarks, t.CUST_PHOTO, t.PAN_PHOTO, t.AADHAR_FRNT_TOP, t.AADHAR_FRNT_BOTTOM, t.AADHAR_BACK, 'REJECTED' status from lms_los.KARZA_KYC_DETAILS_HIS_NEW t where to_date(t.verified_date) >= to_date('1', 'dd-mm-yyyy') and to_date(t.verified_date) <= to_date('3-11-2023', 'dd-mm-yyyy')";
        //        List<ExternalImageProperties> List = objDbConnectionHandler.GetRecords<ExternalImageProperties>(query, DbConnectionHandler.SQLMode.Query, null);
        //        if (List.Count() > 0)
        //        {
        //            objResponse.ExternalImageDetails = List;
        //            objResponse.status.code = APIStatus.success;
        //            objResponse.status.message = "Success";
        //            objResponse.status.flag = ProcessStatus.success;
        //        }
        //        else
        //        {
        //            objResponse.status.code = APIStatus.failed;
        //            objResponse.status.message = "No record found";
        //            objResponse.status.flag = ProcessStatus.failed;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        objResponse.status.code = APIStatus.failed;
        //        objResponse.status.message = Convert.ToString(ex);
        //        objResponse.status.flag = ProcessStatus.failed;
        //    }
        //    return objResponse;
        //}


    }
}
