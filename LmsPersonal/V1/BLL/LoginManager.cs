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
using System.Security.Cryptography;
using System.IO;
using System.Text;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;

namespace LMSAPI.V1.BLL
{
    public class LoginManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        private static byte[] EncryptStringToBytes(string plainText, byte[] key, byte[] iv)
        {
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException(nameof(plainText));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException("IV");
            using (RijndaelManaged rijndaelManaged = new RijndaelManaged())
            {
                rijndaelManaged.Mode = CipherMode.CBC;
                rijndaelManaged.Padding = PaddingMode.PKCS7;
                rijndaelManaged.FeedbackSize = 128;
                rijndaelManaged.Key = key;
                rijndaelManaged.IV = iv;
                ICryptoTransform encryptor = rijndaelManaged.CreateEncryptor(rijndaelManaged.Key, rijndaelManaged.IV);
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                            streamWriter.Write(plainText);
                        return memoryStream.ToArray();
                    }
                }
            }
        }


        public LoginResponse GetEncryptedData(LoginRequest _loginRequest)
        {
            LoginResponse loginResponse = new LoginResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                byte[] bytes1 = Encoding.UTF8.GetBytes("8080808080808080");
                byte[] bytes2 = Encoding.UTF8.GetBytes("8080808080808080");
                string encryptedText = Convert.ToBase64String(EncryptStringToBytes(_loginRequest.ENCRYPTED_TEXT, bytes1, bytes2));
                string encryptedTextpwd = Convert.ToBase64String(EncryptStringToBytes(_loginRequest.ENCRYPTED_TEXT_PWD, bytes1, bytes2));
                if (encryptedText!=string.Empty)
                {
                    loginResponse.EncryptedText = encryptedText;
                    loginResponse.EncryptedTextPwd = encryptedTextpwd;
                    loginResponse.status.code = APIStatus.success;
                    loginResponse.status.message = "Success";
                    loginResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loginResponse.status.code = APIStatus.no_Data_Found;
                    loginResponse.status.message = "No Data Found";
                    loginResponse.status.flag = ProcessStatus.success;
                }               
            }
            catch (Exception ex)
            {
                loginResponse.status.flag = ProcessStatus.failed;
                loginResponse.status.code = APIStatus.exception;
                loginResponse.status.message = ex.Message;
            }
            return loginResponse;
        }
        public PayuLogResponse AddPayuLog(PayuLogRequest _payuLogRequest)
        {
            PayuLogResponse payuLogResponse = new PayuLogResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                // _CMD.Add("insert into TBL_PAYU_TRAN_TRACK(LOAN_ID,TRA_DT,AMOUNT,TRA_START_TIME,PAYU_TRA_ID,ORDER_ID)values('" + _payuLogRequest.LOAN_ID + "',sysdate," + _payuLogRequest.AMOUNT + ",sysdate,'" + _payuLogRequest.PAYU_TRA_ID + "','" + _payuLogRequest.ORDER_ID + "')");   
                _CMD.Add("insert into TBL_PAYU_TRAN_TRACK(LOAN_ID,TRA_DT,AMOUNT,TRA_START_TIME,PAYU_TRA_ID,ORDER_ID,GST,CESS,PAYMENTMODE,PAYAMOUNT)values('" + _payuLogRequest.LOAN_ID + "',sysdate," + _payuLogRequest.AMOUNT + ",sysdate,'" + _payuLogRequest.PAYU_TRA_ID + "','" + _payuLogRequest.ORDER_ID + "'," + _payuLogRequest.gst + "," + _payuLogRequest.cess + "," + _payuLogRequest.paymentmode + "," + _payuLogRequest.payamt + ")");
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    payuLogResponse.status.code = APIStatus.success;
                    payuLogResponse.status.message = "Success";
                    payuLogResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    payuLogResponse.status.code = APIStatus.failed;
                    payuLogResponse.status.message = "Insertion Failed";
                    payuLogResponse.status.flag = ProcessStatus.failed;
                }           
            }
            catch (Exception ex)
            {
                payuLogResponse.status.flag = ProcessStatus.failed;
                payuLogResponse.status.code = APIStatus.exception;
                payuLogResponse.status.message = ex.Message;
            }
            return payuLogResponse;
        }
        public PayuLogResponse UpdatePayuLog(PayuLogUpdateRequest _payuLogRequest)
        {
            PayuLogResponse payuLogResponse = new PayuLogResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                //  _CMD.Add("update lms_los.TBL_PAYU_TRAN_TRACK set STATUS =" + _payuLogRequest.STATUS + ",TRA_END_TIME = sysdate where PAYU_TRA_ID = '" + _payuLogRequest.PAYU_TRA_ID + "'");
                // _CMD.Add("insert into lms_los.TBL_PAYU_TRAN_TRACK_His select t.* from lms_los.tbl_payu_tran_track t where t.PAYU_TRA_ID = '" + _payuLogRequest.PAYU_TRA_ID + "'");
                _CMD.Add("update lms_los.TBL_PAYU_TRAN_TRACK set STATUS =" + _payuLogRequest.STATUS + ",TRA_END_TIME = sysdate where PAYU_TRA_ID = '" + _payuLogRequest.PAYU_TRA_ID + "'");
                _CMD.Add("insert into lms_los.TBL_PAYU_TRAN_TRACK_His select t.* from lms_los.tbl_payu_tran_track t where t.PAYU_TRA_ID = '" + _payuLogRequest.PAYU_TRA_ID + "' and nvl(t.status,0)=1");
                _CMD.Add("delete from lms_los.TBL_PAYU_TRAN_TRACK  where  PAYU_TRA_ID = '" + _payuLogRequest.PAYU_TRA_ID + "' and nvl(status,0)=1");
                // _CMD.Add("update tbl_payu_tran_track_his set STATUS =" + _payuLogRequest.STATUS + ",TRA_END_TIME = sysdate where PAYU_TRA_ID = '" + _payuLogRequest.PAYU_TRA_ID + "' and  nvl(t.status,0)<>1");
            
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    payuLogResponse.status.code = APIStatus.success;
                    payuLogResponse.status.message = "Success";
                    payuLogResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    payuLogResponse.status.code = APIStatus.failed;
                    payuLogResponse.status.message = "Insertion Failed";
                    payuLogResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                payuLogResponse.status.flag = ProcessStatus.failed;
                payuLogResponse.status.code = APIStatus.exception;
                payuLogResponse.status.message = ex.Message;
            }
            return payuLogResponse;
        }


        public GetPayuResponse getPayuDetails(PayuTransIdRequest request)
        {
            GetPayuResponse response = new GetPayuResponse();
            List<GetPayuDetailsProperties> result = new List<GetPayuDetailsProperties>();
            string query = "";

            try
            {
                query = "select t.loan_id,t.tra_dt,t.amount,t.status,t.order_id from lms_los.tbl_payu_tran_track t where t.payu_tra_id='"+ request.payu_transId + "'";
                result = objDbConnectionHandler.GetRecords<GetPayuDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if(result.Count>0)
                {
                    response.payuDtl = result;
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
            }
            catch(Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message =ex.Message;
            }
            return response;
        }
        public GetPayuResponse getPayuDetailsByStatusID()
        {
            GetPayuResponse response = new GetPayuResponse();
            List<GetPayuDetailsProperties> result = new List<GetPayuDetailsProperties>();
            string query = "";

            try
            {
                query = "select t.loan_id,t.tra_dt,t.amount,t.status,t.order_id,t.PAYU_TRA_ID from lms_los.tbl_payu_tran_track t where nvl(t.status,0) = 0";
                result = objDbConnectionHandler.GetRecords<GetPayuDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (result.Count > 0)
                {
                    response.payuDtl = result;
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
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message;
            }
            return response;
        }
    }
}
