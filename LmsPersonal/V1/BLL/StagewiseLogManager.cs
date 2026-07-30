using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
   
    public class StagewiseLogManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public StagewiseLogResponse SaveLog(StagewiseLogRequest request)
        {
            StagewiseLogResponse response = new StagewiseLogResponse();
          
            try
            {
                List<string> _CMD = new List<string>();
                _CMD.Clear();

                _CMD.Add("insert into  Stagewise_log_details(customer_id,stage,log_date) values('" + request.CUSTOMER_ID + "','" + request.STAGE + "',sysdate)");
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
                    response.status.message = "Insertion Failed";
                    response.status.flag = ProcessStatus.failed;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }
    }
}
