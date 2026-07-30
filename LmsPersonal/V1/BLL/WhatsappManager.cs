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
namespace LMSAPI.V1.BLL
{
    public class WhatsappManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public WhatsappResponse GetCustDetails(getCustDetailsRequest request)
        {
            WhatsappResponse whatsappResponse = new WhatsappResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                int count = objDbConnectionHandler.ExecuteScalar<int>("select count(*) from cust_whatsapp_dtl t where Cust_id='" + request.custID + "' and status_id=1", DbConnectionHandler.SQLMode.Query, null);

                if (count > 0)
                {
                    whatsappResponse.count = count;
                    whatsappResponse.status.code = APIStatus.success;
                    whatsappResponse.status.message = "Success";
                    whatsappResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    whatsappResponse.status.code = APIStatus.no_Data_Found;
                    whatsappResponse.status.message = "No Data Found";
                    whatsappResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                whatsappResponse.status.flag = ProcessStatus.failed;
                whatsappResponse.status.code = APIStatus.exception;
                whatsappResponse.status.message = ex.Message;
            }
            return whatsappResponse;
        }
        public WhatsappResponse GetCustData(getCustDataRequest request)
        {
            WhatsappResponse whatsappResponse = new WhatsappResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
               string phoneno = objDbConnectionHandler.GetRecord<string>("select PHONENUMBER from cust_whatsapp_dtl t where cust_id='" + request.custID + "'", DbConnectionHandler.SQLMode.Query, null);

                if (phoneno != string.Empty)
                {
                    whatsappResponse.phoneNo = phoneno;
                    whatsappResponse.status.code = APIStatus.success;
                    whatsappResponse.status.message = "Success";
                    whatsappResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    whatsappResponse.status.code = APIStatus.no_Data_Found;
                    whatsappResponse.status.message = "No Data Found";
                    whatsappResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                whatsappResponse.status.flag = ProcessStatus.failed;
                whatsappResponse.status.code = APIStatus.exception;
                whatsappResponse.status.message = ex.Message;
            }
            return whatsappResponse;
        }
        public InstCollectionResponse AddWhatsappDtl(WhatsappRequest _whatsappRequest)
        {
            InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
            objDbConnectionHandler = new DbConnectionHandler();           
            try
            {              
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("insert into Cust_Whatsapp_Dtl(Cust_Id,Phonenumber,Agreestatus,Status_Id,Updated_On)values('" + _whatsappRequest.CUST_ID + "','" + _whatsappRequest.PHONENO + "'," + _whatsappRequest.AGREE_STATUS + "," + _whatsappRequest.STATUS_ID + ",sysdate)");

                int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                if (result > 0)
                {
                    instCollectionResponse.status.code = APIStatus.success;
                    instCollectionResponse.status.message = "Success";
                    instCollectionResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    instCollectionResponse.status.code = APIStatus.failed;
                    instCollectionResponse.status.message = "Insertion Failed";
                    instCollectionResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                instCollectionResponse.status.flag = ProcessStatus.failed;
                instCollectionResponse.status.code = APIStatus.exception;
                instCollectionResponse.status.message = ex.Message;
            }
            return instCollectionResponse;            
        }      
    }
}
