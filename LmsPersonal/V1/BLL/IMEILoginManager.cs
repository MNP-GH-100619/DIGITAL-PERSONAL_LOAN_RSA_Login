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
namespace LMSAPI.V1.BLL
{
    public class IMEILoginManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
       
        public PayuLogResponse AddIMEILogin(IMEILoginRequest iMEILoginRequest)
        {
            PayuLogResponse payuLogResponse = new PayuLogResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                if (iMEILoginRequest.IMEI_NO == string.Empty)
                {
                    iMEILoginRequest.IMEI_NO = "123456789123456";
                }
                if (iMEILoginRequest.MAC_ADDRESS == string.Empty)
                {
                    iMEILoginRequest.MAC_ADDRESS = "111";
                }
                if (iMEILoginRequest.IP_ADDRESS == string.Empty)
                {
                    iMEILoginRequest.IP_ADDRESS = "111";
                }               
                _CMD.Add("insert into IMEILogin(IMEINO,TRA_DT,IP_ADDRESS,MAC_ADDRESS,CUSTOMER_ID,TRANSACTION_TYPE)values('" + iMEILoginRequest.IMEI_NO + "',sysdate," + iMEILoginRequest.IP_ADDRESS + ",'" + iMEILoginRequest.MAC_ADDRESS + "','" + iMEILoginRequest.CUST_ID + "','" + iMEILoginRequest.TRAN_TYPE + "')");               
                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    payuLogResponse.status.code = APIStatus.success;
                    payuLogResponse.status.message = "Success";
                    payuLogResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    payuLogResponse.status.code = APIStatus.success;
                    payuLogResponse.status.message = "Success";
                    payuLogResponse.status.flag = ProcessStatus.success;
                }           
            }
            catch (Exception ex)
            {
                payuLogResponse.status.code = APIStatus.success;
                payuLogResponse.status.message = "Success";
                payuLogResponse.status.flag = ProcessStatus.success;
            }
            return payuLogResponse;
        }      
    }
}
