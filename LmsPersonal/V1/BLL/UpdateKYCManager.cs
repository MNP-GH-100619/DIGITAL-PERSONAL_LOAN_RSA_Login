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
    public class UpdateKYCManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public UpdateKYCResponse UpdateCustomerKycDtls(UpdateKYCRequest request)
        {
            UpdateKYCResponse response = new UpdateKYCResponse();
            if (request.REMARKS == "")
            {
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.pl_customer_kyc_details v where v.cust_id='" + request.CustomerID + "'", DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    DynamicParameters dynamicParameters = new DynamicParameters();
                    DynamicParameters dynamicParameters1 = new DynamicParameters();
                    DynamicParameters dynamicParameters2 = new DynamicParameters();
                    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                    DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];
                    DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
                    List<string> _CMD = new List<string>();
                    List<string> _CMD1 = new List<string>();
                    List<string> _CMD2 = new List<string>();
                    List<string> _CMD3 = new List<string>();

                    //  _CMD.Add("insert into lms_los.PL_CUSTOMER_KYC_DETAILS_HIS select * from lms_los.pl_customer_kyc_details where cust_id='" + request.CustomerID+ "'");
                    _CMD.Add("update lms_los.pl_customer_kyc_details set status_id='" + request.STATUS_ID + "'where cust_id='" + request.CustomerID + "'");

                    if (!string.IsNullOrEmpty(request.AadharPhoto1))
                    {
                        dynamicParameters.Add("aadhar1", Convert.FromBase64String(request.AadharPhoto1), DbType.Binary, ParameterDirection.Input);
                        _CMD1.Add("update lms_los.pl_customer_kyc_details set aadhar_photo1=:aadhar1 where cust_id='" + request.CustomerID + "'");
                    }
                    if (!string.IsNullOrEmpty(request.AadharPhoto2))
                    {
                        dynamicParameters1.Add("aadhar2", Convert.FromBase64String(request.AadharPhoto2), DbType.Binary, ParameterDirection.Input);
                        _CMD2.Add("update lms_los.pl_customer_kyc_details set aadhar_photo2=:aadhar2 where cust_id='" + request.CustomerID + "'");
                    }
                    if (!string.IsNullOrEmpty(request.PANPhoto))
                    {
                        dynamicParameters2.Add("pan", Convert.FromBase64String(request.PANPhoto), DbType.Binary, ParameterDirection.Input);
                        _CMD3.Add("update lms_los.pl_customer_kyc_details set pan_photo=:pan where cust_id='" + request.CustomerID+ "'");
                    }
                    dynamicParameterList[0] = dynamicParameters;
                    dynamicParameterList1[0] = dynamicParameters1;
                    dynamicParameterList2[0] = dynamicParameters2;

                    int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                        objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);
                        objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);

                      //  response.status.message = "Updated Successfully";
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Updation Failed";
                        response.status.flag = ProcessStatus.failed;
                    }



                }
                else
                {
                    response.status.message = "invalid customer_id";
                    response.status.code = APIStatus.failed;
                    response.status.flag = ProcessStatus.failed;
                }
            }
            else
            {
                int count = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.pl_customer_kyc_details v where v.cust_id='" + request.CustomerID + "'", DbConnectionHandler.SQLMode.Query, null);
                if(count>0)
                {
                    string query = "update lms_los.pl_customer_kyc_details set REMARKS='"+request.REMARKS+ "',status_id='" + request.STATUS_ID + "'  where cust_id='" + request.CustomerID + "'";
                    int result = objDbConnectionHandler.ExecuteNonQuery(query, DbConnectionHandler.SQLMode.Query, null);
                    if(result>0)
                    {
                       // response.status.message = "Added Successfully";
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;

                    }
                    else
                    {
                        response.status.code = APIStatus.failed;
                        response.status.message = "Updation Failed";
                        response.status.flag = ProcessStatus.failed;

                    }

                }
                else
                {

                    response.status.message = "invalid customer_id";
                    response.status.code = APIStatus.failed;
                    response.status.flag = ProcessStatus.failed;

                }

            }

            return response;

        }
        public KYCReportResponse Getreport(KYCReportRequest request)
        {
            KYCReportResponse response = new KYCReportResponse();
            try
            {
                //string query = "select t.*,case t.status_id when '1' then 'APPROVED' when '2' then 'REJECTED' end status from lms_los.PL_CUSTOMER_KYC_DETAILS t where t.status_id =" + request.Status + " and t.enter_date between to_date('" + request.Fromdate + "', 'dd-mm-yyyy') and to_date('" + request.Todate + "', 'dd-mm-yyyy')";
                string query = "select t.cust_id,t.aadharno,t.panno,t.status_id,t.enter_by,t.enter_date,t.verified_by,t.verified_date,t.remarks, case t.status_id when '1' then 'APPROVED' when '2' then 'REJECTED' end status from lms_los.PL_CUSTOMER_KYC_DETAILS t where t.status_id = " + request.Status + " and t.enter_date between to_date('" + request.Fromdate + "', 'dd-mm-yyyy') and to_date('" + request.Todate + "', 'dd-mm-yyyy')";
                List<KYCReportProperties> reportdatalist = objDbConnectionHandler.GetRecords<KYCReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (reportdatalist.Count > 0)
                {
                    response.KYClist = reportdatalist;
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
        public KYCReportPhotoResponse Getphotoreport(KycReportPhotoRequest request)
        {
            KYCReportPhotoResponse response = new KYCReportPhotoResponse();
            try
            {
                string query = "select t.cust_photo, t.pan_photo, t.aadhar_photo1, t.aadhar_photo2 from lms_los.PL_CUSTOMER_KYC_DETAILS t where t.cust_id = '" + request.CUST_ID + "'";
                List<KYCReportPhotoProperties> photolist = objDbConnectionHandler.GetRecords<KYCReportPhotoProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (photolist.Count > 0)
                {
                    response.KYClist = photolist;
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
        public ThirdPartyInfoResponse Getpldata()
        {
            ThirdPartyInfoResponse response = new ThirdPartyInfoResponse();
            try
            {
                string query = "select t.vendorname,t.vendoraddress,t.purpose from thirdparty_plinfo t where t.status=1";
                List<ThirdPartyInfoProperties> datalist = objDbConnectionHandler.GetRecords<ThirdPartyInfoProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (datalist.Count > 0)
                {
                    response.pldatalist = datalist;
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

    }
}
