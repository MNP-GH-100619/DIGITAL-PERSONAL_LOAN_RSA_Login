using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class AppDenyConstentManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public DenyConstentResponse add (DenyConstentRequest req)
        {
            DenyConstentResponse res = new DenyConstentResponse();
            string cmd;
            List<string> cmd1=new List<string>(); 
            try
            {
                
                
                string str1 = "select count (*) from lms_los.tbl_pl_app_deny_consents t where t.cust_id='" + req.cust_id + "'";
                int count = objDbConnectionHandler.GetRecord<int>(str1, DbConnectionHandler.SQLMode.Query, null);
                if (count == 0)
                {

                    for (int i = 0; i < req.DenyAllowList.Count; i++)
                    {
                        cmd1.Add("insert into lms_los.tbl_pl_app_deny_consents(cust_id ,TITTLE_ID, DENY_ALLOW_STATUS,ENTERED_DATE )values('" + req.cust_id + "'," + req.DenyAllowList[i].id + "," + req.DenyAllowList[i].deny_allow_status + ",to_date(sysdate,'dd-mm-yyyy'))");
                       
                    }
                    int result = objDbConnectionHandler.ExecuteNonQuery(cmd1.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                        res.msg = "Success";
                        
      
                       res.status.code = APIStatus.success;
                        res.status.message = "Success";
                        res.status.flag = ProcessStatus.success;



                    }
                    else
                    {
                        res.msg = "Failed to Add";
                        res.status.code = APIStatus.failed;
                        res.status.message = "Failed";
                        res.status.flag = ProcessStatus.failed;


                    }

                   

                }
                else
                {
                    cmd1.Add("insert into lms_los.TBL_PL_APP_DENY_CONSENTS_HIS select * from lms_los.TBL_PL_APP_DENY_CONSENTS t where t.cust_id ='" + req.cust_id + "'");
                    cmd1.Add("delete from lms_los.TBL_PL_APP_DENY_CONSENTS t where t.cust_id ='" + req.cust_id + "'");
                    //int result = objDbConnectionHandler.ExecuteNonQuery(cmd, DbConnectionHandler.SQLMode.Query, null);

                    for (int i = 0; i < req.DenyAllowList.Count; i++)
                    {
                        cmd1.Add("insert into lms_los.tbl_pl_app_deny_consents(cust_id ,TITTLE_ID, DENY_ALLOW_STATUS,ENTERED_DATE )values('" + req.cust_id + "'," + req.DenyAllowList[i].id + "," + req.DenyAllowList[i].deny_allow_status + ",to_date(sysdate,'dd-mm-yyyy'))");


                    }
                    int result1 = objDbConnectionHandler.ExecuteNonQuery(cmd1.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result1 > 0)
                    {
                        res.msg = "Success";
                        res.status.code = APIStatus.success;
                        res.status.message = "Success";
                        res.status.flag = ProcessStatus.success;


                    }
                    else
                    {
                        res.msg = "Failed to Add";
                        res.status.code = APIStatus.failed;
                        res.status.message = "Failed";
                        res.status.flag = ProcessStatus.failed;


                    }
                }
            }
            catch(Exception ex)
            {
                res.status.flag = ProcessStatus.failed;
                res.status.code = APIStatus.exception;
                res.status.message = ex.Message;

            }


            return res;
            

        }
        public GetDenyConstentResponse getdata(GetDenyConstentRequest req)
        {
            GetDenyConstentResponse res = new GetDenyConstentResponse();
            List<DensyconstentProperties> getdata = new List<DensyconstentProperties>();
            string query;
             query = "select p.tittle_id as id, p.tittle, p.tittle_content, t.deny_allow_status from lms_los.TBL_PL_APP_DENY_CONSENTS t, lms_los.TBL_PL_DENY_CONSTENT p where t.tittle_id = p.tittle_id and t.cust_id='" + req.cust_id+"'";
            getdata= objDbConnectionHandler.GetRecords<DensyconstentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
            if(getdata.Count==0)
            {
                query = "select p.tittle_id as id, p.tittle, p.tittle_content,'1' as deny_allow_status from   lms_los.TBL_PL_DENY_CONSTENT p";
                getdata = objDbConnectionHandler.GetRecords<DensyconstentProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                res.cust_status = 0;
                res.DenyList = getdata;
                res.status.code = APIStatus.failed;
                res.status.message = "no data found";
                res.status.flag = ProcessStatus.failed;

            }
            else
            {
               

                res.cust_status = 1;
                res.DenyList = getdata;
                res.status.code = APIStatus.success;
                res.status.message = "Success";
                res.status.flag = ProcessStatus.success;

            }
            return res;


        }
    }
}
