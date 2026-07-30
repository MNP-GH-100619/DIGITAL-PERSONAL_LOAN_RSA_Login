using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class SMSDataManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();      
        public SMSDataResponse sendSMS(SMSDataRequest smsDataRequest)
        {
            SMSDataResponse smsDataResponse = new SMSDataResponse();
            string strOutMsg = string.Empty;
            int smsSeq = 0;
            int smsid = 0;
            string strResult="";
            List<string> cmd = new List<string>();
            try
            {
                string query = "select lms_los.fn_pl_Sms('" + smsDataRequest .CustomerID + "','" + smsDataRequest.LoanID + "'," +
                    "'" + smsDataRequest.CustomerName + "'," + smsDataRequest.Amount + "," + smsDataRequest.SMSId + ",'" + smsDataRequest.TraDt + "') from dual";
                string message= dbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if(message=="-1")
                { 
                    smsDataResponse.outStatus = 2;
                    smsDataResponse.outputMessage = "SMS not configured";
                }
                else
                {
                    SMSHelper.SMS objSMSHelper = new SMSHelper.SMS();
                    strResult = objSMSHelper.SendSMS(2, smsDataRequest.MobileNo, message,1,"039747");
                    smsSeq = GetKeyValue(smsDataRequest.FirmId, 0, 69, 2);
                    int smsId;
                    smsId = Convert.ToInt32(smsDataRequest.FirmId.ToString() + smsSeq.ToString());
                    cmd.Clear();
                    cmd.Add("insert into pl_sms_dtl(sms_id,sms_phone,send_dt,type,sms_output) values(" + smsId + ",'" + smsDataRequest.MobileNo + "',sysdate,1,'" + strResult + "')");
                    cmd.Add(UpdateKeyValue(smsDataRequest.FirmId, 0, 69, 2));
                    dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    smsDataResponse.outStatus = 1;
                    smsDataResponse.outputMessage = "SMS send Success" +"/"+ message;
                    smsDataResponse.status.code = APIStatus.success;
                    smsDataResponse.status.flag = ProcessStatus.success;
                    smsDataResponse.status.message = "Success";
                }
            }
            catch (Exception ex)
            {

                strOutMsg = ex.Message;
                smsDataResponse.outStatus = 0;
                smsDataResponse.outputMessage = "SMS send failed";
                smsDataResponse.status.code = APIStatus.exception;
                smsDataResponse.status.flag = ProcessStatus.failed;
                smsDataResponse.status.message = ex.Message;
            }
            return smsDataResponse;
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
        public SendOTPResponse sendOtp(string customerID)
        {
            SendOTPResponse sendOTPResponse = new SendOTPResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            string flg = string.Empty;
            //System.Text.RegularExpressions.Regex reg = new System.Text.RegularExpressions.Regex("^([6-9]{1})([0-9]{9})$");
            try
            {
                string query = "select phone2 from mana0809.customer where cust_id = '" + customerID + "'";
                string phoneno = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);

                string otp = generateOTP();
                int formModeValue = 1;
              
                var SendSmsmessage = smsOTP(1, otp, Convert.ToInt64(phoneno),0, formModeValue, Convert.ToInt64(0));
                string insertMessage = InsertOtp(otp.ToString(), Convert.ToInt64(phoneno),"10188", 0);
                sendOTPResponse.OTP = otp;
                sendOTPResponse.status.code = APIStatus.success;
                sendOTPResponse.status.message = "Success";
                sendOTPResponse.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                sendOTPResponse.status.code = APIStatus.internalexception;
                sendOTPResponse.status.message = ex.Message;
                sendOTPResponse.status.flag = ProcessStatus.failed;

            }
            return sendOTPResponse;
        }


        /// <summary>
        /// Will Return the sms response
        /// </summary>
        /// <param name="firmId">Organization code</param>
        /// <param name="strOTP">OTP to be send</param>
        /// <param name="strMobile"> Mobile No of Customer</param>
        /// <param name="Type"> Type 0 -Send OTP 1- Resend OTP</param>
        /// <param name="formMode"> Form Mode 1-Add 2-Modify </param>
        /// <param name="oldMobile"> Old Mobile No of Customer</param>
        private string smsOTP(int firmId, string strOTP, long strMobile, int Type, int formMode, long oldMobile)
        {
            string strResult = string.Empty;
            string messageStr = string.Empty;
            string mobileNo = string.Empty;                       
            string smsCode = "039747";
            int smsSeq = 0;
            int smsid = 0;
            SMSHelper.SMS smsHelper = new SMSHelper.SMS();
            List<string> cmd = new List<string>();
            try
            {
                if (Type == 0)
                {
                    messageStr = "Dear Client, Welcome to Manappuram Family!Your reg. code-" + strOTP + "";
                    mobileNo = Convert.ToString(strMobile);
                    strResult = smsHelper.SendSMS(2, mobileNo, messageStr, 1, smsCode);                  
                    smsSeq = GetKeyValue(firmId, 0, 69, 2);
                    int smsId;
                    smsId = Convert.ToInt32(firmId.ToString() + smsSeq.ToString());
                    cmd.Clear();
                    cmd.Add("insert into pl_sms_dtl(sms_id,sms_phone,send_dt,type,sms_output) values(" + smsId + ",'" + strMobile + "',sysdate,1,'" + strResult + "')");
                    cmd.Add(UpdateKeyValue(firmId, 0, 69, 2));
                    dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                }                
            }
            catch (Exception ex)
            {
                strResult = ex.Message;
            }

            return strResult;
        }
        private string InsertOtp(string strOTP, long strMobile, string custEmpCode, int type)
        {
            string strResult = string.Empty;
            List<string> cmd = new List<string>();
            try
            {
                int duration = 30;
                int status = 0;
                var otpQuery = string.Empty;
                DateTime endTime = DateTime.Now.AddMinutes(Convert.ToDouble(duration));
                int countMobile = dbConnectionHandler.GetRecord<int>("select count(*) from customer_otp_details_temp where status_id=0 and mobile='" + strMobile + "'", DbConnectionHandler.SQLMode.Query, null);
                if (countMobile > 0)
                {
                    if (type == 1)
                    {
                        status = 2;
                    }
                    {
                        status = 3;
                    }
                    cmd.Add("update customer_otp_details_temp set status_id=" + status + "  where mobile ='" + strMobile + "'  and status_id=0");
                    cmd.Add("insert into customer_otp_details_temp(mobile,otp,enter_by,enter_date,duration,start_time,end_time,status_id) values ('" + strMobile + "','" + strOTP + "','" + custEmpCode + "',sysdate," + Convert.ToDouble(duration) + ",sysdate, (sysdate + " + (.000694 * Convert.ToDouble(duration)) + "),0)");
                }
                else
                {
                    cmd.Add("insert into customer_otp_details_temp(mobile,otp,enter_by,enter_date,duration,start_time,end_time,status_id) values ('" + strMobile + "','" + strOTP + "','" + custEmpCode + "',sysdate," + Convert.ToDouble(duration) + ",sysdate, (sysdate + " + (.000694 * Convert.ToDouble(duration)) + "),0)");
                }
                dbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                strResult = "OTP Insert Success";
            }
            catch (Exception ex)
            {

                strResult = ex.Message;
            }
            return strResult;
        }
        public int GetKeyValue(int firmId, int branchId, int moduleId, int keyId)
        {

            int value = dbConnectionHandler.GetRecord<int>("select value from key_master  where firm_id=" + firmId + " and branch_id=" + branchId +
                "  and module_id=" + moduleId + "  and key_id=" + keyId + " ", DbConnectionHandler.SQLMode.Query, null);
            return value;
        }
        public string UpdateKeyValue(int firmId, int branchId, int moduleId, int keyId)
        {
            string query = "update key_master set value=value+1 where firm_id = " + firmId + " and branch_id = " + branchId + "  and module_id = " +
                 moduleId + "  and key_id = " + keyId + "";
            return query;
        }
    }
}
