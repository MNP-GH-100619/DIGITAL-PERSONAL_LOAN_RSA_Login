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
    public class NachApprovalManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public NachApprovalResponse GetNachApproval(NachApprovalRequest request)
        {
            NachApprovalResponse response = new NachApprovalResponse();

            try
            {
                string query = "select * from PL_NACH_APPROVAL where ApplicationId = '" + request.Applicationid + "'";
                List<NachApprovalProperties> NachApprovalList = objDbConnectionHandler.GetRecords<NachApprovalProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (NachApprovalList.Count() > 0)
                {
                    response.NachApprovalList = NachApprovalList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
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
        public NachApprovalUpdateResponse NachApprovalUpdate(NachApprovalUpdateRequest request)
        {
            NachApprovalUpdateResponse response = new NachApprovalUpdateResponse();

            try
            {

                DynamicParameters param1 = new DynamicParameters();
                param1.Add("AppId", request.Applicationid, DbType.String, ParameterDirection.Input, 20);
                param1.Add("StatusId", request.Status, DbType.String, ParameterDirection.Input, 20);

                objDbConnectionHandler.ExecuteNonQuery("pl_Sp_NachStatusUpdation", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
                return response;
            }          
            
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }

        public NachApprovalLoadResponse GetNachApprovalLoad(NachApprovalLoad request)
        {
            NachApprovalLoadResponse response = new NachApprovalLoadResponse();

            try
            {
                string query = "select ApplicationId from PL_NACH_APPROVAL where Status = '" + request.Status + "'";
                List<NachApprovalLoadProperties> NachApprovalLoadList = objDbConnectionHandler.GetRecords<NachApprovalLoadProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (NachApprovalLoadList.Count() > 0)
                {
                    response.NachApprovalLoadList = NachApprovalLoadList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "No data found";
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
