using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class MobileAgreementManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public MobileAgreementResponse GetMobileAgreement(MobileAgreementRequest Request)
        {
            MobileAgreementResponse Response = new MobileAgreementResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                query = "select m.loan_id , m.loan_date from mana0809.pl_loan_master m where m.loan_id='"+ Request.LOAN_ID + "'";
                Response=objDbConnectionHandler.GetRecord<MobileAgreementResponse>(query, DbConnectionHandler.SQLMode.Query, null);
                Response.status.code = APIStatus.success;
                Response.status.message = "Success";
                Response.status.flag = ProcessStatus.success;
            }
            catch (Exception ex)
            {
                Response.status.code = APIStatus.failed;
                Response.status.message = ex.Message;
                Response.status.flag = ProcessStatus.failed;
            }
            return Response;
        }
    }

}
