using DataAccessLibrary;
using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class PaymentModeManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PaymentModeResponse GetPaymentModes(int flag, GeneralRequest _generalRequest)
        {
            PaymentModeResponse paymentModeResponse = new PaymentModeResponse();
            string query = string.Empty;
            try
            {
                if (flag == 1)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id in(1,2) and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else if (flag == 2)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=2 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + "and t1.CLEARANCE_METHOD=1 order by t1.PAYMENT_MODE";

                }
                else if (flag == 3)
                {
                    query = "select  t1.PAYMENT_MODE_ID, t1.PAYMENT_MODE, t1.LEDGER_ID,t1.CLEARANCE_METHOD, t1.IS_AUTOMATED_PRESENTATION, t1.STATUS_ID from payment_mode t1 where t1.status_id=3 and t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";

                }
                else
                {
                    query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";


                }
                // query = "select t1.PAYMENT_MODE_ID,t1.PAYMENT_MODE,t1.LEDGER_ID,t1.CLEARANCE_METHOD,t1.IS_AUTOMATED_PRESENTATION,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE from payment_mode t1 where t1.firm_ID = " + _generalRequest.FIRM_ID + " and product_id = " + _generalRequest.PRODUCT_ID + " order by t1.PAYMENT_MODE";
                GeneralManager generalManager = new GeneralManager();
                CommonMasterRequest commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest = new CommonMasterRequest();
                commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                List<CommonMasterProperties> statusList = generalManager.GetCommonMasterData(commonMasterRequest).commonDataList;
                LoansManager loansManager = new LoansManager();
                FirmRequest firmRequest = new FirmRequest();
                firmRequest.FIRM_ID = _generalRequest.FIRM_ID;
                List<AccountSearchProperties> accountList = loansManager.GetAllAccountList(firmRequest).accountList;

                List<PaymentModeProperties> payModeList = objDbConnectionHandler.GetRecords<PaymentModeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (payModeList.Count() > 0 || statusList.Count() > 0)
                {
                    paymentModeResponse.paymentModeList = payModeList;
                    paymentModeResponse.statusList = statusList;
                    paymentModeResponse.accountNoList = accountList;
                    paymentModeResponse.status.code = APIStatus.success;
                    paymentModeResponse.status.message = "Success";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    paymentModeResponse.status.code = APIStatus.no_Data_Found;
                    paymentModeResponse.status.message = "No Data Found";
                    paymentModeResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                paymentModeResponse.status.flag = ProcessStatus.failed;
                paymentModeResponse.status.code = APIStatus.exception;
                paymentModeResponse.status.message = "Internal Server Error";
              //  string error = objDbConnectionHandler.InsertErrorLog("PaymentMode/getPaymentModes", _generalRequest.ToString(), ex.Message, null);

            }
            return paymentModeResponse;
        }
    }
}
