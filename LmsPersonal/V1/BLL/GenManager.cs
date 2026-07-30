using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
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
    public class GenManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CommonMasterReponses GetCommonMasterData(CommonMasterRequests _commonMasterRequests)
        {

            CommonMasterReponses commonMasterReponse = new CommonMasterReponses();
            if ((_commonMasterRequests.COMMON_DATA_TYPE_ID != 6 && _commonMasterRequests.COMMON_DATA_TYPE_ID != 66 && _commonMasterRequests.COMMON_DATA_TYPE_ID != 67) && _commonMasterRequests.FIRM_ID == 0)
            {
                //commonMasterReponse.status.flag = ProcessStatus.failed;
                //commonMasterReponse.status.code = APIStatus.invalidParameterValue;
                //commonMasterReponse.status.message = "invalid firm id";
                //return commonMasterReponse;

                commonMasterReponse.status.code = APIStatus.success;
                commonMasterReponse.status.message = "Success";
                commonMasterReponse.status.flag = ProcessStatus.success;
                return commonMasterReponse;
            }
            if ((_commonMasterRequests.COMMON_DATA_TYPE_ID == 6 || _commonMasterRequests.COMMON_DATA_TYPE_ID == 66 || _commonMasterRequests.COMMON_DATA_TYPE_ID == 67) && _commonMasterRequests.FIRM_ID != 0)
            {
                commonMasterReponse.status.flag = ProcessStatus.failed;
                commonMasterReponse.status.code = APIStatus.invalidParameterValue;
                commonMasterReponse.status.message = "invalid firm id";
                return commonMasterReponse;
            }
            try
            {
                string query = string.Empty;
                if (_commonMasterRequests.COMMON_DATA_TYPE_ID == 6)
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from lms_los.pl_common_master where status_id = 1  and common_dataType_id = " + _commonMasterRequests.COMMON_DATA_TYPE_ID + " and firm_id = " + _commonMasterRequests.FIRM_ID + " order by DESCRIPTION";
                else
                    query = "select COMMON_DATA_ID,COMMON_DATA_NAME,DESCRIPTION from lms_los.pl_common_master where (status_id = 1 or status_id = 3) and common_dataType_id = " + _commonMasterRequests.COMMON_DATA_TYPE_ID + " and firm_id = " + _commonMasterRequests.FIRM_ID + " order by DESCRIPTION";

                List<CommonMasterProperty> commonDataList = objDbConnectionHandler.GetRecords<CommonMasterProperty>(query, DbConnectionHandler.SQLMode.Query, null);
                if (commonDataList.Count() > 0)
                {
                    commonMasterReponse.commonDataList = commonDataList;
                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;

                    commonMasterReponse.status.code = APIStatus.success;
                    commonMasterReponse.status.message = "Success";
                    commonMasterReponse.status.flag = ProcessStatus.success;
                    return commonMasterReponse;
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
