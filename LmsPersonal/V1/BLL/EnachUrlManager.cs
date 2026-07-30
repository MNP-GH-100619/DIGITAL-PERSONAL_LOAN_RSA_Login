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
    public class EnachUrlManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public EnachUrlResponse EnachUrl(EnachUrlRequest request)
        {
            EnachUrlResponse response = new EnachUrlResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = "select url from lms_los.ENACH_URL where referenceid = '" + request.ReferenceId + "'";
                string url = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (url != " ")
                {
                    response.Url = url;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
                    response.status.flag = ProcessStatus.failed;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                return response;
            }
        }
    }
}
