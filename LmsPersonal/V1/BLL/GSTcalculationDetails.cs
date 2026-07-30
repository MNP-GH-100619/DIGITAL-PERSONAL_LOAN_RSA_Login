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
using LmsPersonal.V1.Models.Properties;

namespace LmsPersonal.V1.BLL
{
    public class GSTcalculationDetails
    {
       // DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();

        public GSTDetailsResponse GstCalculation(GSTCalculationRequest request)
        {
            //objDbConnectionHandler = new DbConnectionHandler();
            GSTDetailsResponse response = new GSTDetailsResponse();
            try
            {
            
                string query = "select fn_cal_gst(" + request.CustId + ",'" +request.paymode + "'," +request.Amount+") from dual";
                response.calculatedGST= dbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (response.calculatedGST!="")
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            return response;
        }
        public GetPaymentModeResponse GtePaymentMode()
        {
            //objDbConnectionHandler = new DbConnectionHandler();
            GetPaymentModeResponse response = new GetPaymentModeResponse();
            List<GetpaymentModesProperties> paymentmode = new List<GetpaymentModesProperties>();
            try
            {

                string query = "select t.* from tbl_paymentmode_charges t where t.status=1";
                response.paymentModes = dbConnectionHandler.GetRecords<GetpaymentModesProperties>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
                if (response.paymentModes.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            return response;
        }
    }
}
