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
    public class VersionManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();       
        public PayuLogResponse AddVersion(VersionRequest _versionRequest)
        {
            PayuLogResponse payuLogResponse = new PayuLogResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();
                _CMD.Add("update pl_version set status_id=0");
                _CMD.Add("insert into pl_version(version_id,status_id,updated_on) values('" + _versionRequest.VERSION_ID + "',1,to_date(sysdate))");               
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
    }
}
