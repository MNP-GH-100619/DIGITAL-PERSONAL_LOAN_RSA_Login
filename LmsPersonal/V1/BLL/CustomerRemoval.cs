using Dapper;
using DataAccessLibrary;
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
    public class CustomerRemoval
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public CustomerRemovalResponce CustomerRemovalfunction(CustomerRemovalRequest RemovalRequest)
        {
            CustomerRemovalResponce CustomerRResponce = new CustomerRemovalResponce();
           
            try
            {
                string strings;
                DynamicParameters param1 = new DynamicParameters();
                param1.Add("custid", RemovalRequest.CustomerID, DbType.String, ParameterDirection.Input, 14);
      
                objDbConnectionHandler.ExecuteNonQuery("lms_los.pl_sp_loan_cancellation", DbConnectionHandler.SQLMode.StoredProcedure, param1);

                CustomerRResponce.status.code = APIStatus.success;
                CustomerRResponce.status.message = "Success";
                CustomerRResponce.status.flag = ProcessStatus.success;
                return CustomerRResponce;
            }
            catch (Exception ex)
            {
                CustomerRResponce.status.code = APIStatus.exception;
                CustomerRResponce.status.message = ex.Message;
                CustomerRResponce.status.flag = ProcessStatus.failed;
                return CustomerRResponce;
            }
        }
    }
}
