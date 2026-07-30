using DataAccessLibrary;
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
    public class SchemaManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public SchemaResponse AddSchemadtls(SchemaRequest Request)
        {
            SchemaResponse Response = new SchemaResponse();
           // DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
           if(Request.STATUS==1)
            {
               

                if (Request.schema_id == 0)
                {
                    try
                    {
                        string query;
                        query = "select t.value from KEY_MASTER t where t.firm_id=1 and t.branch_id=0 and t.key_id=1016";
                        int key_value = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);


                        List<string> _CMD = new List<string>();
                        _CMD.Clear();
                        _CMD.Add("insert into lms_los.pl_scheme_tbl(SCHEME_ID, SCHEME_NAME, PRODUCT_NAME, PRODUCT_ID, VALUE_TYPE, VALUE1, VALUE2, CIBIL_SCORE_RANGE ,INTREST_RATE, PROCESSING_FEE ,VALIDITY_FROM ,VALIDITY_TO ,STATUS, LOAN_AMOUNT_FROM ,LOAN_AMOUNT_TO ,TENURE_FROM ,TENURE_TO ,REQUESTER ,REQUEST_DATE,REMARKS)values(" + key_value + ",'" + Request.SCHEME_NAME + "','" + Request.PRODUCT_NAME + "'," + Request.PRODUCT_ID + ",'" + Request.value_type + "'," + Request.VALUE1 + "," + Request.VALUE2 + "," + Request.CIBIL_SCORE_RANGE + "," + Request.INTREST_RATE + "," + Request.PROCESSING_FEE + ",to_date('" + Request.VALIDITY_FROM + "','dd/mm/yyyy'),to_date('" + Request.VALIDITY_TO + "','dd/mm/yyyy')," + Request.STATUS + "," + Request.LOAN_AMOUNT_FROM + "," + Request.LOAN_AMOUNT_TO + "," + Request.TENURE_FROM + "," + Request.TENURE_TO + ",'" + Request.REQUESTER + "',to_date('" + Request.REQUEST_DATE + "','dd/mm/yyyy'),'" + Request.REMARKS + "')");
                        _CMD.Add("update key_master t set t.value=t.value+1 where t.firm_id=1 and t.branch_id=0 and t.key_id=1016");

                        int result = objDbConnectionHandler.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            Response.SCHEME_ID = key_value;
                            Response.message = "Schema id successfully Created and Schema id =" + Convert.ToString(key_value);
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Success";
                            Response.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            Response.status.code = APIStatus.failed;
                            Response.status.message = "Failed to create schema id ";
                            Response.message = "Failed";
                            Response.status.flag = ProcessStatus.failed;
                        }
                    }
                    catch (Exception ex)
                    {
                        Response.status.flag = ProcessStatus.failed;
                        Response.status.code = APIStatus.exception;
                        Response.status.message = ex.Message;
                    }


                }
                else
                {
                    string query1 = "update lms_los.pl_scheme_tbl t set t.SCHEME_NAME='" + Request.SCHEME_NAME + "',t.PRODUCT_NAME='" + Request.PRODUCT_NAME + "',t. PRODUCT_ID=" + Request.PRODUCT_ID + ",t.VALUE_TYPE='" + Request.value_type + "',t.VALUE1 ='" + Request.VALUE1 + "',t.VALUE2='" + Request.VALUE2 + "',t.CIBIL_SCORE_RANGE=" + Request.CIBIL_SCORE_RANGE + ",t.INTREST_RATE=" + Request.INTREST_RATE + ",t.PROCESSING_FEE=" + Request.PROCESSING_FEE + ",t.VALIDITY_FROM=to_date('" + Request.VALIDITY_FROM + "','dd/mm/yyyy'),t.VALIDITY_TO =to_date('" + Request.VALIDITY_TO + "','dd/mm/yyyy'),LOAN_AMOUNT_FROM =" + Request.LOAN_AMOUNT_FROM + ",t.LOAN_AMOUNT_TO=" + Request.LOAN_AMOUNT_TO + ",t.TENURE_FROM=" + Request.TENURE_FROM + ",t.TENURE_TO=" + Request.TENURE_TO + ",REQUESTER='" + Request.REQUESTER + "',REQUEST_DATE=to_date('" + Request.REQUEST_DATE + "','dd/mm/yyyy'),REMARKS='" + Request.REMARKS + "' where t.SCHEME_ID="+Request.schema_id+"";
                    int result = objDbConnectionHandler.ExecuteNonQuery(query1, DbConnectionHandler.SQLMode.Query, null);
                    
                    try
                    {
                        if (result > 0)
                        {
                           

                            Response.message = "successfully Updated";
                            Response.status.code = APIStatus.success;
                            Response.status.message = "Success";
                            Response.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            Response.status.code = APIStatus.failed;
                            Response.status.message = "Failed to update ";
                            Response.status.flag = ProcessStatus.failed;
                        }
                    }


                    catch (Exception ex)
                    {
                        Response.status.flag = ProcessStatus.failed;
                        Response.status.code = APIStatus.exception;
                        Response.status.message = ex.Message;
                    }
                }


            }
           else if (Request.STATUS==2)
            {
                string query2 = "update lms_los.pl_scheme_tbl t set t.APPROVER= '" + Request.APPROVER + "',t.APPROVE_DATE= to_date('" + Request.APPROVE_DATE+ "','dd/mm/yyyy'),t.REMARKS='"+Request.REMARKS+ "',t.status="+Request.STATUS+" where t.SCHEME_ID=" + Request.schema_id + "";
                int result = objDbConnectionHandler.ExecuteNonQuery(query2, DbConnectionHandler.SQLMode.Query, null);
                try
                {
                    if (result > 0)
                    {

                        Response.message = "successfully Updated";
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed to update ";
                        Response.status.flag = ProcessStatus.failed;
                    }
                }


                catch (Exception ex)
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.exception;
                    Response.status.message = ex.Message;
                }


            }
           else if (Request.STATUS==0)
            {
                string query3 = "delete from  lms_los.pl_scheme_tbl t where t.SCHEME_ID=" + Request.schema_id+" ";
                int result = objDbConnectionHandler.ExecuteNonQuery(query3, DbConnectionHandler.SQLMode.Query, null);
                try
                {
                    if (result > 0)
                    {

                        Response.message = "successfully Updated";
                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.failed;
                        Response.status.message = "Failed to update ";
                        Response.status.flag = ProcessStatus.failed;
                    }
                }


                catch (Exception ex)
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.exception;
                    Response.status.message = ex.Message;
                }

            }


            
           
          //  string cmd1 = "update key_master t set t.value=t.value+1 where t.firm_id=1 and t.branch_id=0 and t.key_id=1016";
          //  int result1 = objDbConnectionHandler.ExecuteNonQuery(cmd1, DbConnectionHandler.SQLMode.Query, null);

            return Response;
        }
        public GetSchemaResponse GetSchemadtls()
        {
            //objDbConnectionHandler = new DbConnectionHandler();
            GetSchemaResponse response = new GetSchemaResponse();
            List<SchemaProperties> schemadata = new List<SchemaProperties>();
            try
            {

                string query = "select t.* from lms_los.pl_scheme_tbl t";
                response.schemalist= objDbConnectionHandler.GetRecords<SchemaProperties>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
                if (response.schemalist.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "no data found";
                    response.status.flag = ProcessStatus.failed;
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
        public GetSchemaResponse Getdtls(GetSchemadtlsbyRequestidRequest request)
        {
            //objDbConnectionHandler = new DbConnectionHandler();
            GetSchemaResponse response = new GetSchemaResponse();
            List<SchemaProperties> schemadata = new List<SchemaProperties>();
            try
            {

                string query = "select t.* from lms_los.pl_scheme_tbl t where t.REQUESTER in (select t.REQUESTER from lms_los.pl_scheme_tbl)";
                response.schemalist = objDbConnectionHandler.GetRecords<SchemaProperties>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
                if (response.schemalist.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "no data found";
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
