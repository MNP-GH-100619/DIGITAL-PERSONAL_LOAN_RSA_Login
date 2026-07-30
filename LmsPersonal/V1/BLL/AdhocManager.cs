using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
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
    public class AdhocManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public AdhocResponse AddAdhocDetails(AdhocRequest adhocRequest)
        {
            AdhocResponse adhocResponse = new AdhocResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("LoanId", adhocRequest.Loan_Id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("UserId", adhocRequest.User_Id, DbType.Int32, ParameterDirection.Input, 14);
                param1.Add("InputData", adhocRequest.Input_Data, DbType.String, ParameterDirection.Input,4000);
                param1.Add("Inputcnt", adhocRequest.Input_cnt, DbType.Int32, ParameterDirection.Input, 14);
                objDbConnectionHandler.ExecuteNonQuery("lms_los.pl_Sp_Adhoc_Collection", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                adhocResponse.status.code = APIStatus.success;
                adhocResponse.status.message = "Success";
                adhocResponse.status.flag = ProcessStatus.success;
                return adhocResponse;
            }
            catch (Exception ex)
            {
                adhocResponse.status.code = APIStatus.exception;
                adhocResponse.status.message = ex.Message;
                adhocResponse.status.flag = ProcessStatus.failed;
                return adhocResponse;
            }
        }
        public AdhocChargeResponse GetChargeDetails(AdhocChargeRequest chargeRequest)
        {
            AdhocChargeResponse chargeResponse = new AdhocChargeResponse();
            try
            {
                string query = string.Empty;
                query = "select CHARGE_ID,CHARGE_CODE,CHARGE_DESCRIPTION from pl_charge_master where FIRM_ID=" + chargeRequest.Firm_Id+ " and STATUS_ID="+ chargeRequest.Status_Id+ " and PRODUCT_ID= "+ chargeRequest.Product_Id+ "";
                List<AdhocChargeProperties> chargeProperties = objDbConnectionHandler.GetRecords<AdhocChargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (chargeProperties != null)
                {
                    chargeResponse.chargeProperties = chargeProperties;
                    chargeResponse.status.code = APIStatus.success;
                    chargeResponse.status.message = "Success";
                    chargeResponse.status.flag = ProcessStatus.success;
                    return chargeResponse;
                }
                else
                {
                    chargeResponse.status.code = APIStatus.no_Data_Found;
                    chargeResponse.status.message = "No Data Found";
                    chargeResponse.status.flag = ProcessStatus.success;
                    return chargeResponse;
                }
            }
            catch (Exception ex)
            {
                chargeResponse.status.flag = ProcessStatus.failed;
                chargeResponse.status.code = APIStatus.exception;
                chargeResponse.status.message = ex.Message;
                return chargeResponse;
            }
        }
        public CommonMasterReponse GetSearchData()
        {
            objDbConnectionHandler = new DbConnectionHandler();

            CommonMasterReponse commonMasterReponse = new CommonMasterReponse();
            try
            {
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 37; //127

                List<CommonMasterProperties> searchList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                if (searchList != null)
                {
                    commonMasterReponse.commonDataList = searchList;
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
