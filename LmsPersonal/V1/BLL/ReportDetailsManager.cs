
using DataAccessLibrary;
using LMSAPI.V1.Models.Properties;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.BLL
{
    public class ReportDetailsManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        //  GeneralDataManager objGeneralManager = new GeneralDataManager();

        //public ReportDetailsResponse getData()
        //{
        //    ReportDetailsResponse response = new ReportDetailsResponse();
        //    List<ReportDetailsProperties> resultset = new List<ReportDetailsProperties>();
        //    List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
        //    List<string> PropertyTypes = new List<string>();
        //    List<string> urls = new List<string>();
        //    List<string> headerName = new List<string>();

        //    string query = "";
        //    try
        //    {
        //        query = "select t.loan_id,t.application_id,t.loan_date,t.customer_id,t.customer_name,t.scheme_id,t.loan_amount from loan_master t where t.product_id=1 and t.branch_id=1 order by t.loan_id";
        //        resultset = objDbConnectionHandler.GetRecords<ReportDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

        //        if (resultset.Count > 0)
        //        {
        //            response.resultset = resultset;

        //            if (resultset != null)
        //            {
        //                Type t = typeof(ReportDetailsProperties);
        //                PropertyInfo[] propInfos = t.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        //                foreach (var propInfo in propInfos)
        //                {
        //                    //PropertyTypes.Add(propInfo.Name + " : " + propInfo.PropertyType);

        //                    //headerName.Add(propInfo.Name.ToUpper().Replace("_", " "));
        //                    propname.Add(new ReportPropertyNames()
        //                    {

        //                        PropertyName = propInfo.Name,
        //                        PropertyType = propInfo.PropertyType.ToString(),
        //                        Header=propInfo.Name.ToUpper().Replace("_", " ")
        //                    });


        //                }


        //                urls.Add("api/v1/LoanApplicants?applicationId=");
        //                response.PropertyTypes = propname;
        //                response.Urls = urls;

        //                response.Status.code = APIStatus.success;
        //                response.Status.flag = ProcessStatus.success;
        //                response.Status.message = "Success";

        //            }
        //            else
        //            {
        //                response.Status.code = APIStatus.No_Data_Found;
        //                response.Status.flag = ProcessStatus.success;
        //                response.Status.message = "No data found";
        //            }


        //        }
        //        return response;
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Status.code = APIStatus.exception;
        //        response.Status.flag = ProcessStatus.failed;
        //        response.Status.message = ex.Message;
        //        return response;
        //    }
        //}


        public ReportsDetailsResponse GetReportDetails(getReportDetailsRequest request)
        {
            ReportsDetailsResponse reportDetailsResponse = new ReportsDetailsResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }

                string query = string.Empty;
                query = "select * from tbl_report_master t where t.product_id="+ request.productId + " and t.firm_id="+ request.firmId + " and t.status=1";
                List<ReportsDetailsProperties> reportdtlList = objDbConnectionHandler.GetRecords<ReportsDetailsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (reportdtlList.Count() > 0)
                {
                    reportDetailsResponse.reportDetailsList = reportdtlList;
                    reportDetailsResponse.status.code = APIStatus.success;
                    reportDetailsResponse.status.message = "Success";
                    reportDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    reportDetailsResponse.status.code = APIStatus.no_Data_Found;
                    reportDetailsResponse.status.message = "No Data Found";
                    reportDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                reportDetailsResponse.status.flag = ProcessStatus.failed;
                reportDetailsResponse.status.code = APIStatus.exception;
                reportDetailsResponse.status.message = ex.Message;
            }
            return reportDetailsResponse;
        }


        public GenerateReportResponse getDataById(DataByIdrequest request)
        {
            GenerateReportResponse response = new GenerateReportResponse();
            List<DataByIdProperties> resultset = new List<DataByIdProperties>();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();
            List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            string result = "";
           
            QueryProperties query_prp = new QueryProperties();
            string query = "";
            try
            {
                query = "select t.query,t.header,t.url,t.url_params Url_Params  from tbl_subreport_dtl t where t.report_id=" + request.report_id + " and t.type='" + request.type + "' ";

                query_prp = objDbConnectionHandler.GetRecord<QueryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (query_prp != null)
                {
                    result = query_prp.query;
                    if (request.parms != null)
                    {
                        string[] parameters_val = request.parms.Split('*');
                        //string[] parameters = query_prp.parameters.Split("||");
                        int i = 0;
                        int j = 0;
                       // int max = parameters.Count() - 1;
                        //if (parameters_val.Count() >= parameters.Count())
                        //{
                            
                            while (i <= parameters_val.Count() - 1)
                            {

                                 j = i+1;
                                //string p = ":p" + j + "";
                                string r = ":r" + j + "";
                        
                                  
                                    result = result.Replace(r.Trim(), parameters_val[i]);
                                   
                               // }
                                i++;
                             
                                
                            }
                       // }

                    }
                    List<string> excuter = new List<string>();
                    excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);

                    foreach (var items in excuter)
                    {
                        dataList.Add(new GetReportsProperties { resultset = items });
                    }


                    response.header = query_prp.header;
                    response.Urls = query_prp.url;
                    response.Url_Params = query_prp.Url_Params;

                    response.resulset = dataList;
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }


                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }



                    return response;
               
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message ;
                return response;
            }
        }



        //public GenerateReportResponse getDrilldows (DrilldownReportsRequest request)
        //{
        //    GenerateReportResponse response = new GenerateReportResponse();
        //    QueryProperties queryprop = new QueryProperties();
        //    List<GetReportsProperties> dataList = new List<GetReportsProperties>();

        //    string query = "";

        //    try
        //    {
        //        query = "select t.query,t.header,t.url, t.url_params  from tbl_report_dtl t  where t.report_id=" + request.report_id + "  and t.level_no=" + request.level_no + " and t.link_field='" + request.link_field + "' and t.type='" + request.type + "' and t.comboid is null";
        //        queryprop = objDbConnectionHandler.GetRecord<QueryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
        //        query = queryprop.query;
        //        if(request.parms!=null)
        //        {
        //            string[] parameters = request.parms.Split('*');

        //            for(int i=0;i<=parameters.Count()-1;i++)
        //            {



        //                //if (parameters[i].Split("||").Count() > 0)
        //                //{
        //                if(parameters[i].Contains("||")==true)
        //                {
        //                    string[] dates = parameters[i].Split("||");
        //                    if (dates.Count() > 0)
        //                    {
        //                        query = query.Replace(":d1", '\'' + Convert.ToDateTime(dates[0]).ToString("dd/MMM/yyyy") + '\'').Replace(":d2", '\'' + Convert.ToDateTime(dates[1]).ToString("dd/MMM/yyyy") + '\'');
        //                        query = query.Replace(":d3", '\'' + Convert.ToDateTime(dates[0]).ToString("dd/MMM/yyyy") + '\'').Replace(":d4", '\'' + Convert.ToDateTime(dates[1]).ToString("dd/MMM/yyyy") + '\'');
        //                    }

        //                }
        //                else
        //                {
        //                    query = query.Replace(":r" + i + 1 + "", parameters[i]);
        //                }


        //                //}


        //            }

        //        }
        //        if (request.link_value != null)
        //        {
        //            query = query.Replace(":l1", request.link_value);
        //        }
        //        List<string> excuter = new List<string>();
        //        excuter = objDbConnectionHandler.GetRecords<string>(query, DbConnectionHandler.SQLMode.Query, null);

        //        foreach (var items in excuter)
        //        {
        //            dataList.Add(new GetReportsProperties { resultset = items });
        //        }
        //        string links = "select t.link_fields from tbl_report_linkfields t where t.report_id="+request.report_id+" and t.level_no="+request.level_no+"";
        //        string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
        //        response.header = queryprop.header;
        //        response.Urls = queryprop.url;
        //        response.Url_Params = queryprop.Url_Params;
        //        response.link_fields = linkfields;
        //        response.resulset = dataList;
        //        response.status.message = "success";
        //        response.status.flag = ProcessStatus.success;
        //        response.status.code = APIStatus.success;

        //        return response;
        //    }
        //    catch(Exception ex)
        //    {
        //        response.status.message =ex.Message+ query;
        //        response.status.flag = ProcessStatus.failed;
        //        response.status.code = APIStatus.exception;
        //        return response;
        //    }

        //}


        public GenerateReportResponse getDrilldows(DrilldownReportsRequest request)
        {
            GenerateReportResponse response = new GenerateReportResponse();
            QueryProperties queryprop = new QueryProperties();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();

            string query = "";

            try
            {
                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }

                //query = "select t.query,t.header,t.url, t.url_params,t.x_param,t.y_param  from mana0809.tbl_report_dtl t  where t.report_id=" + request.report_id + "  and t.level_no=" + request.level_no + " and t.link_field='" + request.link_field + "' and t.type='" + request.type + "' and t.comboid is null  and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                query = "select t.query,t.header,t.url, t.url_params,t.x_param,t.y_param  from tbl_report_dtl t  where t.report_id=" + request.report_id + "  and t.level_no=" + request.level_no + " and t.link_field='" + request.link_field + "' and t.type='" + request.type + "' and t.comboid is null  and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                queryprop = objDbConnectionHandler.GetRecord<QueryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                query = queryprop.query;
                if (request.parms != null)
                {
                    string[] parameters = request.parms.Split('*');

                    for (int i = 0; i <= parameters.Count() - 1; i++)
                    {



                        //if (parameters[i].Split("||").Count() > 0)
                        //{
                        if (parameters[i].Contains("||") == true)
                        {
                            string[] dates = parameters[i].Split("||");
                            if (dates.Count() > 0)
                            {
                                query = query.Replace(":d1", '\'' + Convert.ToDateTime(dates[0]).ToString("dd/MMM/yyyy") + '\'').Replace(":d2", '\'' + Convert.ToDateTime(dates[1]).ToString("dd/MMM/yyyy") + '\'');
                                query = query.Replace(":d3", '\'' + Convert.ToDateTime(dates[0]).ToString("dd/MMM/yyyy") + '\'').Replace(":d4", '\'' + Convert.ToDateTime(dates[1]).ToString("dd/MMM/yyyy") + '\'');
                            }

                        }
                        else
                        {
                            query = query.Replace(":r" + i + 1 + "", parameters[i]);
                        }


                        //}


                    }

                }
                if (request.link_value != null)
                {
                    query = query.Replace(":l1", request.link_value);
                }
                List<string> excuter = new List<string>();
                excuter = objDbConnectionHandler.GetRecords<string>(query, DbConnectionHandler.SQLMode.Query, null);

                foreach (var items in excuter)
                {
                    dataList.Add(new GetReportsProperties { resultset = items });
                }
                //string links = "select t.link_fields from mana0809.tbl_report_linkfields t where t.report_id=" + request.report_id + " and t.level_no=" + request.level_no + " and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                string links = "select t.link_fields from tbl_report_linkfields t where t.report_id=" + request.report_id + " and t.level_no=" + request.level_no + " and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                //string chklevel = "select max(t.level_no) from mana0809.tbl_report_dtl t where t.report_id=" + request.report_id + " and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                string chklevel = "select max(t.level_no) from tbl_report_dtl t where t.report_id=" + request.report_id + " and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                int lastlevelchk = objDbConnectionHandler.GetRecord<int>(chklevel, DbConnectionHandler.SQLMode.Query, null);
                if (lastlevelchk == Convert.ToInt32(request.level_no))
                {
                    response.last_level = 1;
                }
                else
                {
                    response.last_level = 0;
                }
                response.header = queryprop.header;
                response.Urls = queryprop.url;
                response.Url_Params = queryprop.Url_Params;
                response.link_fields = linkfields;
                response.resulset = dataList;
                response.x_param = queryprop.x_param;
                response.y_param = queryprop.y_param;
                response.status.message = "success";
                response.status.flag = ProcessStatus.success;
                response.status.code = APIStatus.success;

                return response;
            }
            catch (Exception ex)
            {
                response.status.message = ex.Message + query;
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                return response;
            }

        }



        public GenerateReportResponse getReportLvl3(DataByIdrequest request)
        {
            GenerateReportResponse response = new GenerateReportResponse();
            List<DataByIdProperties> resultset = new List<DataByIdProperties>();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();
            List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            string result = "";
        
            QueryProperties query_prp = new QueryProperties();
            string query = "";
            try
            {
                query = "select t.rptlevel3_query query,t.rptlevel3_header header,' '  url_params,' ' url  from tbl_subreport_dtl t where t.report_id=" + request.report_id+" and t.type='"+request.type+"'";

                query_prp = objDbConnectionHandler.GetRecord<QueryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (query_prp != null)
                {
                    result = query_prp.query;
                    if (request.parms != null)
                    {
                        string[] parameters_val = request.parms.Split('*');
                        //string[] parameters = query_prp.parameters.Split("||");
                        int i = 0;
                        int j = 0;
                       

                            while (i <= parameters_val.Count() - 1)
                            {

                                j = i + 1;
                                //string p = ":p" + j + "";
                                string r = ":r" + j + "";
                              
                                    result = result.Replace(r.Trim(), parameters_val[i]);                             
                                i++;
                              
                            }
                      //  }

                    }
                    List<string> excuter = new List<string>();
                    excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);

                    foreach (var items in excuter)
                    {
                        dataList.Add(new GetReportsProperties { resultset = items });
                    }


                    response.header = query_prp.header;
                    response.Urls = query_prp.url;
                    response.Url_Params = query_prp.Url_Params;

                    response.resulset = dataList;
                    response.status.code = APIStatus.success;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "Success";
                }


                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }



                return response;

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message;
                return response;
            }
        }



        //public PresentationDataResponse getPresendationData(PresentationRptRequest request)
        //{
        //    PresentationDataResponse response = new PresentationDataResponse();
        //    List<PresentationRptProperties> resultset = new List<PresentationRptProperties>();
        //    string query = "";
        //    try
        //    {
        //        query = "select t.* from vw_presentation_rpt t  where 1=1";
        //        string[] chkList = request.Checkflag.Split('*');
        //        if(chkList[0]=="1") 
        //        {
        //            query += "and t.PMDType='"+request.PMDType+"'";
        //        }
        //        if(chkList[1]=="1")
        //        {
        //            query += "and to_date(t.Duedate)>='"+Convert.ToDateTime(request.From_DueDate).ToString("dd/MMM/yyyy")+"' and to_date(t.Duedate)<='"+Convert.ToDateTime(request.To_DueDate).ToString("dd/MMM/yyyy")+"'";
        //        }
        //        if(chkList[2]=="1")
        //        {
        //            query += "to_date(t.presentationdate>)='"+ Convert.ToDateTime(request.From_PresentationDate).ToString("dd/MMM/yyyy") + "' and to_date(t.presentationdate)<='"+ Convert.ToDateTime(request.To_PresentationDate).ToString("dd/MMM/yyyy") + "'";
        //        }
        //        resultset = objDbConnectionHandler.GetRecords<PresentationRptProperties>(query, DbConnectionHandler.SQLMode.Query, null);
        //        if(resultset.Count>0)
        //        {
        //            response.resultset = resultset;

        //            response.Status.code = APIStatus.success;
        //            response.Status.flag = ProcessStatus.success;
        //            response.Status.message = "Success";
        //        }
        //        else
        //        {
        //            response.Status.code = APIStatus.No_Data_Found;
        //            response.Status.flag = ProcessStatus.success;
        //            response.Status.message = "No data found";
        //        }
        //        return response;

        //    }
        //    catch(Exception ex)
        //    {
        //        response.Status.code = APIStatus.exception;
        //        response.Status.flag = ProcessStatus.failed;
        //        response.Status.message = ex.Message;
               
        //        return response;
        //    }


        //}










        public GenerateReportResponse GenerateReport(GenerateReportRequests request)
        {
            GenerateReportResponse response = new GenerateReportResponse();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();
            ReportParamsProperties params_name = new ReportParamsProperties();
            List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            QueryProperties query_prp = new QueryProperties();
            string query = "";
           
            string result = "";
            try
            {
                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }

                query = "select t.report_parm1,t.report_parm2,t.report_parm22,t.report_parm3,t.report_parm41,t.report_parm42,t.report_parm5,t.chart_type from tbl_report_master t where t.report_id=" + request.reportId+ " and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                params_name = objDbConnectionHandler.GetRecord<ReportParamsProperties>(query, DbConnectionHandler.SQLMode.Query, null);
         
                query = "select t.query,t.header,t.url,t.url_params Url_Params,l.link_fields,t.x_param,t.y_param from tbl_report_dtl t,tbl_report_linkfields l where t.report_id=l.report_id and t.level_no=l.level_no and t.report_id=" + request.reportId+" and t.type='"+request.type+ "' and t.comboid is null and t.level_no=0 and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                query_prp = objDbConnectionHandler.GetRecord<QueryProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (params_name != null)
                {
                    result = query_prp.query;

                    result = result.Replace(":r1", request.param1).Replace(":r21", '\'' + Convert.ToDateTime(request.param2).ToString("dd/MMM/yyyy")+ '\'').Replace(":r22", '\'' + Convert.ToDateTime(request.param3).ToString("dd/MMM/yyyy")+ '\'');
                    if (params_name.report_parm3 != null)
                    {
                       // string param3 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=2", DbConnectionHandler.SQLMode.Query, null);
                        result += "and " + params_name.report_parm3 + "='"+request.param4+"'";
                    }
                    if(params_name.report_parm5!=null)
                    {
                        //string param5 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=3", DbConnectionHandler.SQLMode.Query, null);
                        result += "and " + params_name.report_parm5 + "='"+request.param5+"'";
                    }
                    if(params_name.report_parm41!=null & params_name.report_parm42 != null)
                    {
                        result = result.Replace(":r31", '\'' + Convert.ToDateTime(request.param6).ToString("dd/MMM/yyyy") + '\'').Replace(":r32", '\'' + Convert.ToDateTime(request.param7).ToString("dd/MMM/yyyy") + '\'');

                    }
                    List<string> excuter = new List<string>();
                    excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);

                    foreach(var items in excuter)
                    {
                        dataList.Add(new GetReportsProperties { resultset = items });
                    }

                    string links = "select t.link_fields from tbl_report_linkfields t where t.report_id=" + request.reportId + " and t.level_no=0 and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                    string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                    if (dataList.Count>0)
                    {

                     //   urls.Add("api/v1/LoanParameters/CustomerInfo?ApplicationId=");
                        response.header = query_prp.header;
                        response.Urls = query_prp.url;
                        response.Url_Params = query_prp.Url_Params;
                        response.link_fields = linkfields;
                        response.ChartType = params_name.chart_type;
                        response.resulset = dataList;
                        response.x_param = query_prp.x_param;
                        response.y_param = query_prp.y_param;
                        response.status.code = APIStatus.success;
                        response.status.flag = ProcessStatus.success;
                     
                        response.status.message = "Success" ;
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "No data found";
                    }
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }
                return response;
            }
            catch(Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message =ex.Message+ result;

                return response;
            }
        }
        public GenerateNewReportResponse GeneratneweReport(GetNewDataReportRequest request)
        {
            GenerateNewReportResponse response = new GenerateNewReportResponse();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();
            ReportParamsProperties params_name = new ReportParamsProperties();
            List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            QueryNewReportProperties query_prp = new QueryNewReportProperties();
            List<QueryNewReportProperties> qry_prp_list = new List<QueryNewReportProperties>();
            string query = "";
            int Querry_Format = 0;
            byte[] imageData;
            string result = "";
            string base64String = "";
            int dtlreqoid = 0;
            if (request.DtlreportId==0)
            {
                dtlreqoid = 101;
                
            }
            else
            {
                dtlreqoid = request.DtlreportId;

            }

            try
            {
                query = "select t.report_parm1,t.report_parm2,t.report_parm22,t.report_parm3,t.report_parm41,t.report_parm42,t.report_parm5,t.chart_type from tbl_report_master t where t.report_id=" + request.reportId + "  and t.product_id="+request.ProductId+" and t.firm_id="+request.FirmID+"";
                params_name = objDbConnectionHandler.GetRecord<ReportParamsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t.query,t.header,t.url,t.url_params Url_Params,t.view_model,t.main_header,t.align_status,t.sub_rpt_id,t.Style_Format,t.querry_format from tbl_report_dtl t where t.report_id=" + request.reportId + " and t.type='" + request.type + "' and t.level_no=0 and t.report_dtl_id=" + dtlreqoid+ "  and t.product_id="+request.ProductId+" and t.firm_id="+request.FirmID+"";
                query_prp = objDbConnectionHandler.GetRecord<QueryNewReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (params_name != null)
                {
                    result = query_prp.query;
                    Querry_Format = query_prp.querry_format;
                    List<string> excuter = new List<string>();
                    if (Querry_Format == 0)
                    {
                        result = result.Replace(":l1", request.loan_id.ToString());
                        
                        excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);
                        foreach (var items in excuter)
                        {
                            dataList.Add(new GetReportsProperties { resultset = items });
                        }
                    }
                    else
                    {
                     imageData  = objDbConnectionHandler.GetRecord<byte[]>(result, DbConnectionHandler.SQLMode.Query, null);
                        base64String = Convert.ToBase64String(imageData, 0, imageData.Length);
                        
                    }

                    
                    string links = "select t.link_fields from tbl_report_linkfields t where t.report_id=" + request.reportId + " and t.level_no=0 and t.product_id="+request.ProductId+" and t.firm_id="+request.FirmID+"";
                    string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                    string buttonHeader = objDbConnectionHandler.GetRecord<string>("select t.button_header from tbl_report_master t where t.report_id="+request.reportId+ " and  t.product_id=" + request.ProductId + " and t.firm_id=" + request.FirmID + "", DbConnectionHandler.SQLMode.Query, null);
                    if (dataList.Count > 0)
                    {                      
                        response.header = query_prp.header;
                        response.Urls = query_prp.url;
                        response.Url_Params = query_prp.Url_Params;
                        response.link_fields = linkfields;
                        response.view_model = query_prp.view_model;
                        response.main_header = query_prp.main_header;
                        response.align_status = query_prp.align_status;
                        response.resulset = dataList;
                        response.DisplayImage = base64String;
                        response.buttonHeader = buttonHeader;
                        response.sub_rpt_id = query_prp.sub_rpt_id;
                        response.status.code = APIStatus.success;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "Success";
                        response.ChartType = params_name.chart_type;
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "No data found";
                    }
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }
                return response;
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message + result;

                return response;
            }
        }
        public  ComboFillResponse combofill(ComboFillRequest request)
        {
            ComboFillResponse response = new ComboFillResponse();
            List<ComboFillProperties> resultset = new List<ComboFillProperties>();
           
            string query = "";
            string result_query = "";
            try
            {

                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }

                query = "select t.query from tbl_report_dtl t where t.comboid="+request.combo_id+" and t.report_id="+request.report_id+ " and t.product_id="+request.productId+" and t.firm_id="+request.firmId+"";
                 result_query= objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if(result_query!=null)
                {
                    if(request.flag==1)
                    {
                        result_query = result_query.Replace(":r1",request.id);
                    }

                        resultset = objDbConnectionHandler.GetRecords<ComboFillProperties>(result_query, DbConnectionHandler.SQLMode.Query, null);
                    
                  
                    if(resultset.Count>0)
                    {
                        response.resultset = resultset;
                        response.status.code = APIStatus.success;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "Success";
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "No data found";
                    }

                }

                return response;
            }
            catch(Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message;

                return response;
            }

        }



        public GenerateAllReportResponse GeneratReport(GetNewDataReportRequest request)
        {
            GenerateAllReportResponse response = new GenerateAllReportResponse();
            List<GetReportsProperties> dataList = new List<GetReportsProperties>();
            ReportParamsProperties params_name = new ReportParamsProperties();
            List<ReportPropertyNames> propname = new List<ReportPropertyNames>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            List<QueryNewReportProperties> query_prp = new List<QueryNewReportProperties>();
            List<QueryNewReportProperties> qry_prp_list = new List<QueryNewReportProperties>();
            List<string> header = new List<string>();
            List<string> url = new List<string>();
            List<string> url_params = new List<string>();
            List<string> view_model = new List<string>();
            List<string> main_header = new List<string>();
            List<string> align_status = new List<string>();
            List<string> sub_rpt_id = new List<string>();
            List<string> reportDtlid = new List<string>();
            string query = "";
            int Querry_Format = 0;
            byte[] imageData;
            string result = "";
            string base64String = "";
            int dtlreqoid = 0;
            if (request.DtlreportId == 0)
            {
                dtlreqoid = 101;

            }
            else
            {
                dtlreqoid = request.DtlreportId;

            }

            try
            {
                query = "select t.report_parm1,t.report_parm2,t.report_parm22,t.report_parm3,t.report_parm41,t.report_parm42,t.report_parm5,t.chart_type from tbl_report_master t where t.report_id=" + request.reportId + "  and t.product_id=" + request.ProductId + " and t.firm_id=" + request.FirmID + "";
                params_name = objDbConnectionHandler.GetRecord<ReportParamsProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t.query,t.header,t.url,t.url_params Url_Params,t.view_model,t.main_header,t.align_status,t.sub_rpt_id,t.Style_Format,t.querry_format,t.report_dtl_id from tbl_report_dtl t where t.report_id=" + request.reportId + " and t.type='" + request.type + "' and t.level_no=0 and t.product_id=" + request.ProductId + " and t.firm_id=" + request.FirmID + "";
                query_prp = objDbConnectionHandler.GetRecords<QueryNewReportProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (params_name != null)
                {
                   foreach(var loopvar in query_prp)
                    {
                        result = loopvar.query;
                        Querry_Format = loopvar.querry_format;
                        List<string> excuter = new List<string>();
                        if (Querry_Format == 0)
                        {
                            result = result.Replace(":l1", request.loan_id.ToString());

                            excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);
                            foreach (var items in excuter)
                            {
                                dataList.Add(new GetReportsProperties { resultset = items });
                            }
                        }
                        else
                        {
                            imageData = objDbConnectionHandler.GetRecord<byte[]>(result, DbConnectionHandler.SQLMode.Query, null);
                            base64String = Convert.ToBase64String(imageData, 0, imageData.Length);

                        }
                        header.Add(loopvar.header);
                        url.Add(loopvar.url);
                        url_params.Add(loopvar.Url_Params);
                        view_model.Add(loopvar.view_model);
                        main_header.Add(loopvar.main_header);
                        align_status.Add(loopvar.align_status);
                        sub_rpt_id.Add(loopvar.sub_rpt_id.ToString());
                        reportDtlid.Add(loopvar.report_dtl_id.ToString());
                    }
                    string links = "select t.link_fields from tbl_report_linkfields t where t.report_id=" + request.reportId + " and t.level_no=0 and t.product_id=" + request.ProductId + " and t.firm_id=" + request.FirmID + "";
                    string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                    string buttonHeader = objDbConnectionHandler.GetRecord<string>("select t.button_header from tbl_report_master t where t.report_id=" + request.reportId + " and  t.product_id=" + request.ProductId + " and t.firm_id=" + request.FirmID + "", DbConnectionHandler.SQLMode.Query, null);
                  
                   
                    if (dataList.Count > 0)
                    {
                        response.header = header;
                        response.Urls = url;
                        response.Url_Params = url_params;
                        response.link_fields = linkfields;
                        response.view_model = view_model;
                        response.main_header = main_header;
                        response.align_status = align_status;
                        response.resulset = dataList;
                        response.DisplayImage = base64String;
                        response.buttonHeader = buttonHeader;
                        response.sub_rpt_id = sub_rpt_id;
                        response.status.code = APIStatus.success;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "Success";
                        response.ChartType = params_name.chart_type;
                    }
                    else
                    {
                        response.status.code = APIStatus.no_Data_Found;
                        response.status.flag = ProcessStatus.success;
                        response.status.message = "No data found";
                    }
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.flag = ProcessStatus.success;
                    response.status.message = "No data found";
                }
                return response;
            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message + result;

                return response;
            }
        }


    }
}
