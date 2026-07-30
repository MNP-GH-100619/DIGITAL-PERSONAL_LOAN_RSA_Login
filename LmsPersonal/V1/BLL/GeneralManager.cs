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
using LmsPersonal.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Response;

namespace LMSAPI.V1.BLL
{
    public class GeneralManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CommonMasterReponse GetCommonMasterData(CommonMasterRequest _commonMasterRequest)
        {
            
            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            //if (_commonMasterRequest.COMMON_DATA_TYPE_ID != 6 && _commonMasterRequest.COMMON_DATA_TYPE_ID != 66 && _commonMasterRequest.COMMON_DATA_TYPE_ID != 67) 
            //{
            //    commonMasterReponse.status.flag = ProcessStatus.failed;
            //    commonMasterReponse.status.code = APIStatus.invalidParameterValue;
            //    commonMasterReponse.status.message = "invalid firm id";
            //    return commonMasterReponse;
            //}
            //if (_commonMasterRequest.COMMON_DATA_TYPE_ID == 6 || _commonMasterRequest.COMMON_DATA_TYPE_ID == 66 || _commonMasterRequest.COMMON_DATA_TYPE_ID == 67) 
            //{
            //    commonMasterReponse.status.flag = ProcessStatus.failed;
            //    commonMasterReponse.status.code = APIStatus.invalidParameterValue;
            //    commonMasterReponse.status.message = "invalid firm id";
            //    return commonMasterReponse;
            //}
            try
            {
                string query = string.Empty;
                if (_commonMasterRequest.COMMON_DATA_TYPE_ID == 6 )
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from common_master where status_id = 1  and common_dataType_id = " + _commonMasterRequest.COMMON_DATA_TYPE_ID + " order by DESCRIPTION";
                else
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from common_master where (status_id = 1 or status_id = 3) and common_dataType_id = " + _commonMasterRequest.COMMON_DATA_TYPE_ID + " order by DESCRIPTION";
                List<CommonMasterProperties> commonDataList = objDbConnectionHandler.GetRecords<CommonMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (commonDataList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = commonDataList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    commonMasterReponse.status.code = APIStatus.no_Data_Found;
                    commonMasterReponse.status.message = "No Data Found";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.exception;
                commonMasterReponse.status.message = ex.Message;
            }
            return commonMasterReponse;
        }
     
       
    }
}
