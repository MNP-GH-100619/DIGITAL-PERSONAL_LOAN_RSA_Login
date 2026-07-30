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
using LmsPersonal.V1.Models.Response;
using static LMSAPI.V1.Models.Request.CustomerRequest;

namespace LMSAPI.V1.BLL
{
    public class CustomerManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public CustomerResponse AddCustomerKycDtls(CustomerRequest Request)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            DynamicParameters dynamicParameters = new DynamicParameters();
            DynamicParameters dynamicParameters1 = new DynamicParameters();
            DynamicParameters dynamicParameters2 = new DynamicParameters();
            DynamicParameters dynamicParameters3 = new DynamicParameters();
            DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
            DynamicParameters[] dynamicParameterList3 = new DynamicParameters[1];
            byte[] Data = null;

            CustomerResponse Response = new CustomerResponse();
            try
            {
                List<string> _CMD = new List<string>();
                List<string> _CMD1 = new List<string>();
                List<string> _CMD2 = new List<string>();
                List<string> _CMD3 = new List<string>();
                List<string> _CMD4 = new List<string>();
                _CMD.Clear();
                _CMD1.Clear();

                _CMD2.Clear();
                _CMD3.Clear();
                _CMD4.Clear();

                int custcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.pl_customer_kyc_details v where v.cust_id='"+ Request.CustomerID +"'", DbConnectionHandler.SQLMode.Query, null);
                if (custcnt>0)
                {
                    _CMD.Add("insert into lms_los.PL_CUSTOMER_KYC_DETAILS_HIS select * from lms_los.pl_customer_kyc_details where cust_id='" + Request.CustomerID +"'");
                    _CMD.Add("delete from lms_los.pl_customer_kyc_details where cust_id='" + Request.CustomerID + "'");
                }
                _CMD.Add("insert into lms_los.pl_customer_kyc_details(CUST_ID,AADHARNO,PANNO,STATUS_ID,ENTER_BY,ENTER_DATE)values('" + Request.CustomerID + "','" + Request.AadharNo + "','" + Request.PANNo + "',1,'" + Request.EnterBy + "',sysdate)");
                if (!string.IsNullOrEmpty(Request.CustomerPhoto))
                {
                    //dynamicParameters.Add("photo", Convert.FromBase64String(Request.CustomerPhoto), DbType.Binary, ParameterDirection.Input);
                    Data = Convert.FromBase64String(Request.CustomerPhoto);
                    dynamicParameters.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                    _CMD1.Add("update lms_los.pl_customer_kyc_details set cust_photo=: data where cust_id='" + Request.CustomerID + "'");
                }
                if (!string.IsNullOrEmpty(Request.PANPhoto))
                {
                    dynamicParameters1.Add("pan", Convert.FromBase64String(Request.PANPhoto), DbType.Binary, ParameterDirection.Input);
                    _CMD2.Add("update lms_los.pl_customer_kyc_details set pan_photo=:pan where cust_id='" + Request.CustomerID + "'");
                }
                if (!string.IsNullOrEmpty(Request.AadharPhoto1))
                {
                    dynamicParameters2.Add("aadhar1", Convert.FromBase64String(Request.AadharPhoto1), DbType.Binary, ParameterDirection.Input);
                    _CMD3.Add("update lms_los.pl_customer_kyc_details set aadhar_photo1=:aadhar1 where cust_id='" + Request.CustomerID + "'");
                }
                if (!string.IsNullOrEmpty(Request.AadharPhoto2))
                {
                    dynamicParameters3.Add("aadhar2", Convert.FromBase64String(Request.AadharPhoto2), DbType.Binary, ParameterDirection.Input);
                    _CMD4.Add("update lms_los.pl_customer_kyc_details set aadhar_photo2=:aadhar2 where cust_id='" + Request.CustomerID + "'");
                }

                dynamicParameterList[0] = dynamicParameters;
                dynamicParameterList1[0] = dynamicParameters1;
                dynamicParameterList2[0] = dynamicParameters2;
                dynamicParameterList3[0] = dynamicParameters3;
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    objDbConnectionHandler.ExecuteNonQuery(_CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                    objDbConnectionHandler.ExecuteNonQuery(_CMD2.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList1);
                    objDbConnectionHandler.ExecuteNonQuery(_CMD3.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                    objDbConnectionHandler.ExecuteNonQuery(_CMD4.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList3);
                    Response.outputmessage = "Added Successfully";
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
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }

        public GetCustomerKycDtlsForVerificationResponse GetCustomerKycDtlsForVerification(GetCustomerKycDtlsForVerificationRequest Request)
        {
            GetCustomerKycDtlsForVerificationResponse Response = new GetCustomerKycDtlsForVerificationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select t.cust_id CUSTOMER_ID, t.aadharno, t.panno from lms_los.pl_customer_kyc_details t where t.verified_date is null and to_date(t.enter_date) between to_date('"+ Request .From_dt+ "','dd/mm/yyyy') and to_date('"+ Request .To_dt+ "','dd/mm/yyyy') and t.status_id=1";
                List<GetCustomerKycDtlsForVerificationProperties> List = objDbConnectionHandler.GetRecords<GetCustomerKycDtlsForVerificationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    Response.custList = List;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }


        public GetPhotoDtlsForVerificationResponse GetPhotoDtlsForVerification(GetPhotoDtlsForVerificationRequest Request)
        {
            GetPhotoDtlsForVerificationResponse Response = new GetPhotoDtlsForVerificationResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select j.cust_photo,j.pan_photo,j.aadhar_photo1,j.aadhar_photo2 from lms_los.pl_customer_kyc_details j where j.cust_id='" + Request.Customerid + "'";
                List<GetPhotoDtlsForVerificationProperties> List = objDbConnectionHandler.GetRecords<GetPhotoDtlsForVerificationProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (List.Count() > 0)
                {
                    Response.custphotoList = List;
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }

        public AddcustomerAddressDtlsResponse AddcustomerAddressDtls(AddcustomerAddressDtlsRequest req)
        {
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

            AddcustomerAddressDtlsResponse Response = new AddcustomerAddressDtlsResponse();
            try
            {
               
                 
                int result = objDbConnectionHandler.ExecuteNonQuery("insert into lms_los.customer_address_dtls values('"+req.customer_id+"','"+req.name+"',to_date('"+req.dob+"','dd-MM-yyyy'),'"+req.pan+"','"+req.gender+"','"+req.aadharnum+"','"+req.building_name+"','"+req.locality+"','"+req.street_name+"','"+req.pincode+"','"+req.city+"','"+req.state+"','"+req.country+"','"+req.mobile_num+"')", DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    Response.outputmsg = "Inserted successfully";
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
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
        public GetKycDtlsResponse GetKycDtls(GetPhotoDtlsForVerificationRequest Request)
        {
            GetKycDtlsResponse Response = new GetKycDtlsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                int custcnt = objDbConnectionHandler.GetRecord<int>("select count(*) from lms_los.pl_customer_kyc_details v where v.cust_id='" + Request.Customerid + "'", DbConnectionHandler.SQLMode.Query, null);
                if (custcnt > 0)
                {
                    Response.outputmessage = "1";
                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.outputmessage = "0";
                    Response.status.code = APIStatus.no_Data_Found;
                    Response.status.message = "No Data Found";
                    Response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
    }
}
