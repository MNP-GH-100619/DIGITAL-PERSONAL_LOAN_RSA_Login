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
    public class PaymentManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public PaymentResponse isLastEmi(PaymentRequest paymentRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            PaymentResponse response = new PaymentResponse();
            try
            {
              //  string query = "select count(*) from MANA0809.PL_LOAN_INSTALLMENT_DTL t where t.installment_amount <> t.principal_rcvd + t.interest_rcvd and t.loan_id = " + paymentRequest.loan_id + "" ;
              string query= "select count(*) from MANA0809.PL_LOAN_INSTALLMENT_DTL t where t.principal_rcvd = 0 and t.interest_rcvd = 0 and t.loan_id = " + paymentRequest.loan_id + "";
                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);

                if (count == 1)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "use settlement option";
                    response.status.flag = ProcessStatus.success;
                }
                else if (count > 1)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "use installment option";
                    response.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }

            return response;
        }
        public BillingResponse checkbilling()
        {
            objDbConnectionHandler = new DbConnectionHandler();
            BillingResponse response = new BillingResponse();
            try
            {
                //  string query = "select count(*) from MANA0809.PL_LOAN_INSTALLMENT_DTL t where t.installment_amount <> t.principal_rcvd + t.interest_rcvd and t.loan_id = " + paymentRequest.loan_id + "" ;
                string query = "select count(*) from mana0809.pl_loan_tran t where t.descr like '%TFR INST %' and t.tra_dt=trunc(sysdate)";
                int count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);

                if (count > 0)
                {
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.failed;
                    response.status.message = "Failed";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }

            return response;
        }

    }
}
