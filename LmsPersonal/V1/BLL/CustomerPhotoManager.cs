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
    public class CustomerPhotoManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public CustomerPhotoResponse AddCustomerPhoto(CustomerPhotoRequest request)
        {
            CustomerPhotoResponse Response = new CustomerPhotoResponse();
            try
            {
                List<string> CMD = new List<string>();
                List<string> CMD1 = new List<string>();
                DynamicParameters dynamicParameters1 = new DynamicParameters();
                DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
                //DynamicParameters[] dynamicParameterList1 = new DynamicParameters[1];

                //OracleParameter[] upParam = new OracleParameter[3];
                //OracleParameter upParam1 = new OracleParameter();


                byte[] Data = null;

                if (request.Attachment != null)
                {
                    CMD.Add("insert into pl_customer_photo(cust_id) values ('" + request.CustId + "' )");

                    try
                    {
                        Data = Convert.FromBase64String(request.Attachment);
                        dynamicParameters1.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                        

                        //upParam[count] = new OracleParameter("data", OracleDbType.Blob, 4000000);
                        //upParam[count].Value = Convert.FromBase64String(request.fielddocList[count].Attachment);


                    }
                    catch (Exception e)
                    {
                        Response.status.code = APIStatus.invalidParameterValue;
                        Response.status.message = "Please provide a valid document";
                        Response.status.flag = ProcessStatus.success;
                        return Response;
                    }
                    CMD1.Add("update pl_customer_photo set  cust_photo=: data where cust_id='" + request.CustId + "'");
                    dynamicParameterList2[0] = dynamicParameters1;

                }

                int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                if (result > 0)
                {
                    int result2 = objDbConnectionHandler.ExecuteNonQuery(CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                    //int result2 = dbConnectionHandler.ExecuteNonQuery(null,upParam);
                    if (result2 > 0)
                    {
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.Message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }

                    Response.status.code = APIStatus.success;
                    Response.status.message = "Success";
                    Response.Message = "Success";
                    Response.status.flag = ProcessStatus.success;
                }
                else
                {
                    Response.status.code = APIStatus.failed;
                    Response.status.message = "Failed";
                    Response.Message = "Failed";
                    Response.status.flag = ProcessStatus.failed;
                }
            }

            catch (Exception ex)
            {
                Response.status.flag = ProcessStatus.failed;
                Response.status.code = APIStatus.exception;
                Response.status.message = ex.Message;
            }
            return Response;
        }
    }
}
