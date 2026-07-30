using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class OTPManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();

        public OTPResponse GetOTP(OTPRequest request)
        {
            OTPResponse response = new OTPResponse();
            string flg = string.Empty;

            try
            {
                string otp = generateOTP();
                string qry = "update tbl_pl_otp_dtl t set t.status=2 where t.mobile='"+request.mobileNo+"' and t.status=0";
                dbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);
                var SendSmsmessage = smsOTP(1, otp, Convert.ToInt64(request.mobileNo), 0);
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.internalexception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;

            }
            return response;
        }

        public VerifyOTPResponse VerifyOTP(VerifyOTPRequest request)
        {
            VerifyOTPResponse response = new VerifyOTPResponse();
            string qry = "";
            qry = "select count(*) from tbl_pl_otp_dtl t where t.mobile='" + request.mobile + "' and t.otp='" + request.OTP + "' and t.status=0";
            int value = dbConnectionHandler.GetRecord<int>(qry, DbConnectionHandler.SQLMode.Query, null);
            if (value == 1)
            {
                qry = "select t.cust_id,t.cust_name,t.pl_eligibility,t.slno,t.kyc_typ,t.photo_stat,t.pl_roi,t.pl_tenure,t.neft_stat from tbl_pl_customer_template t where substr(t.mobile,-10)='"+request.mobile+"' and t.status_id=1";
                response.customerTemplateList= dbConnectionHandler.GetRecords<OTPCustomerTemplateProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                if (response.customerTemplateList.Count > 0)
                {
                    qry = "select * from tbl_pl_customer t where t.cust_id='"+ response.customerTemplateList[0].slno + "'";
                    response.customerList= dbConnectionHandler.GetRecords<OTPCustomerProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                    qry = "select * from tbl_pl_customer_detail t where t.cust_id='" + response.customerTemplateList[0].slno + "'";
                    response.customerDetailList = dbConnectionHandler.GetRecords<OTPCustomerDetailProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                    qry = "select * from tbl_pl_identity_dtl t where t.cust_id='" + response.customerTemplateList[0].slno + "'";
                    response.customerIdentityList = dbConnectionHandler.GetRecords<OTPIdentityProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                    qry = "select * from tbl_pl_neft_customer t where t.cust_id='" + response.customerTemplateList[0].slno + "'";
                    response.neftCustomerList = dbConnectionHandler.GetRecords<OTPNeftCustomerProperties>(qry, DbConnectionHandler.SQLMode.Query, null);
                    qry = "update tbl_pl_otp_dtl t set t.status=1,t.verifieddate=sysdate where t.mobile='"+request.mobile+"' and t.otp='"+request.OTP+"' and t.status=0";
                    dbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "You are not Eligible";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            else
            {
                qry = "update tbl_pl_otp_dtl t set t.status=3,t.verifieddate=sysdate where t.mobile='" + request.mobile + "' and t.status=0";
                dbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);
                response.status.code = APIStatus.success;
                response.status.message = "OTP Verification Failed";
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }

        public EligiblityCheckingResponse EligibilityChecking(EligibilityCheckingRequest request)
        {
            EligiblityCheckingResponse response = new EligiblityCheckingResponse();
            try
            {
                string query = "select count(*) from pl_customer t where t.customer_id='" + request.CustId + "'";
                long count = dbConnectionHandler.GetRecord<long>(query, DbConnectionHandler.SQLMode.Query, null);
                if (count > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "EligibilityAlready Exists";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    string querycheck = "select t.category_id from pl_scheme_detail t where t.roi=" + request.maxROI + " and t.status_id=1";
                    long category = dbConnectionHandler.GetRecord<long>(querycheck, DbConnectionHandler.SQLMode.Query, null);

                    string Eligibilityinsert = "Insert into pl_customer(CUSTOMER_ID,CUSTOMER_NAME,MAXPREAPPROVEDAMOUNT,MAXTENURE,MAXROI,CUSTOMER_CATEGORY)values('" + request.CustId + "','" + request.customerName + "'," + request.maxAmount + "," + request.maxTennure + "," + request.maxROI + "," + category + ")";
                    response.result = dbConnectionHandler.ExecuteNonQuery(Eligibilityinsert, DbConnectionHandler.SQLMode.Query, null);
                    if (response.result != 0)
                    {
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }

                    else
                    {
                        response.status.code = APIStatus.success;
                        response.status.message = "Success";
                        response.status.flag = ProcessStatus.success;
                    }
                }
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.failed;
                response.status.message = ex.ToString();
                response.status.flag = ProcessStatus.success;
            }
            return response;
        }

        private string generateOTP()
        {
            int lenthofpass = 6;
            string allowedChars = "";
            allowedChars = "1,2,3,4,5,6,7,8,9,0,";
            char[] sep = new[] { ',' };
            string[] arr = allowedChars.Split(sep);
            string otpString = "";
            string temp = "";
            Random rand = new Random();
            for (int i = 0; i <= lenthofpass - 1; i++)
            {
                temp = arr[rand.Next(0, arr.Length)];
                otpString += temp;
            }
            return otpString;
        }

        private string smsOTP(int firmId, string strOTP, long strMobile, int Type)
        {
            string strResult = string.Empty;
            string messageStr = string.Empty;
            string mobileNo = string.Empty;
            string smsCode = "039747";
            int smsSeq = 0;
            SMSHelper.SMS smsHelper = new SMSHelper.SMS();
            List<string> cmd = new List<string>();
            try
            {
                if (Type == 0)
                {
                    messageStr = "Your transaction code is " + strOTP + ". Entering the above code in this APP "
                               + "will be considered as your explicit consent for sharing your personal information "
                               + "to MAFIL personal loan division. Please proceed if this is agreeable to you.";
                    mobileNo = Convert.ToString(strMobile);
                    strResult = smsHelper.SendSMS(2, mobileNo, messageStr, 1, smsCode);
                    smsSeq = GetKeyValue(firmId, 0, 69, 5);
                    cmd.Clear();
                    cmd.Add("insert into TBL_PL_OTP_DTL(OTPID,MOBILE,OTP,TRADT,STATUS) values(" + smsSeq + ",'" + strMobile + "','" + strOTP + "',sysdate,0)");
                    cmd.Add(UpdateKeyValue(firmId, 0, 69, 5));
                    dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                }
            }
            catch (Exception ex)
            {
                strResult = ex.Message;
            }

            return strResult;
        }

        public int GetKeyValue(int firmId, int branchId, int moduleId, int keyId)
        {
            string qry = "select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
                         " and module_id=" + moduleId + "  and key_id=" + keyId + " ";
            int value = dbConnectionHandler.GetRecord<int>(qry, DbConnectionHandler.SQLMode.Query, null);
            return value;
        }

        public string UpdateKeyValue(int firmId, int branchId, int moduleId, int keyId)
        {
            string query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
                 moduleId + "  and key_id = " + keyId + "";
            return query;
        }


        private string agreementOTP(int firmId, string strOTP, string strMobile, int Type)
        {
            string strResult = string.Empty;
            string messageStr = string.Empty;
            string mobileNo = string.Empty;
            string smsCode = "039747";
            int smsSeq = 0;
            SMSHelper.SMS smsHelper = new SMSHelper.SMS();
            List<string> cmd = new List<string>();
            try
            {
                if (Type == 0)
                {
                    messageStr = "Your transaction code is " + strOTP + ". Entering the above code in this APP "
                               + "will be considered as your explicit consent for accepting the terms & conditions of loan agreement "
                               + "of MAFIL digital personal loan. Please proceed if this is agreeable to you.";
                    mobileNo = Convert.ToString(strMobile);
                    strResult = smsHelper.SendSMS(2, mobileNo, messageStr, 1, smsCode);
                    smsSeq = GetKeyValue(firmId, 0, 69, 5);
                    cmd.Clear();
                    cmd.Add("update tbl_pl_otp_dtl t set t.status=2,t.verifieddate=sysdate where t.mobile='" + strMobile + "' and t.status=0");
                    cmd.Add("insert into TBL_PL_OTP_DTL(OTPID,MOBILE,OTP,TRADT,STATUS) values(" + smsSeq + ",'" + strMobile + "','" + strOTP + "',sysdate,0)");
                    cmd.Add(UpdateKeyValue(firmId, 0, 69, 5));
                    dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                }
            }
            catch (Exception ex)
            {
                strResult = ex.Message;
            }

            return strResult;
        }

        public OTPResponse GetAgreementOTP(OTPRequest request)
        {
            OTPResponse response = new OTPResponse();
            string flg = string.Empty;

            try
            {
                string otp = generateOTP();
                var SendSmsmessage = agreementOTP(1, otp, request.mobileNo, 0);
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.internalexception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;

            }
            return response;
        }

        public VerifyOTPResponse VerifyAgreementOTP(VerifyOTPRequest request)
        {
            VerifyOTPResponse response = new VerifyOTPResponse();
            string qry = "";
            qry = "select count(*) from tbl_pl_otp_dtl t where t.mobile='" + request.mobile + "' and t.otp='" + request.OTP + "' and t.status=0";
            int value = dbConnectionHandler.GetRecord<int>(qry, DbConnectionHandler.SQLMode.Query, null);
            if (value == 1)
            {
                    qry = "update tbl_pl_otp_dtl t set t.status=1,t.verifieddate=sysdate where t.mobile='" + request.mobile + "' and t.otp='" + request.OTP + "' and t.status=0";
                    dbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
            }
            else
            {
                qry = "update tbl_pl_otp_dtl t set t.status=4,t.verifieddate=sysdate where t.mobile='" + request.mobile +  "' and t.status=0";
                dbConnectionHandler.ExecuteNonQuery(qry, DbConnectionHandler.SQLMode.Query, null);
                response.status.code = APIStatus.success;
                response.status.message = "OTP Verification Failed";
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }


    }
}
