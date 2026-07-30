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
    public class ReportDetailsManager1
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public ComboFillResponse1 combofill1(ComboFillRequest1 request)
        {
            ComboFillResponse1 response = new ComboFillResponse1();
            List<ComboFillProperties1> resultset = new List<ComboFillProperties1>();

            string query = "";
            string result_query = "";
            try
            {
                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }

                query = "select t.query from lms_los.tbl_report_dtl t where t.comboid=" + request.combo_id + " and t.report_id=" + request.report_id + " and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                result_query = objDbConnectionHandler.GetRecord<string>(query, DbConnectionHandler.SQLMode.Query, null);
                if (result_query != null)
                {
                    if (request.flag == 1)
                    {
                        result_query = result_query.Replace(":r1", request.id);
                    }

                    resultset = objDbConnectionHandler.GetRecords<ComboFillProperties1>(result_query, DbConnectionHandler.SQLMode.Query, null);


                    if (resultset.Count > 0)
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
            catch (Exception ex)
            {
                response.status.code = APIStatus.exception;
                response.status.flag = ProcessStatus.failed;
                response.status.message = ex.Message;

                return response;
            }

        }

        public GenerateReportResponse1 GenerateReport1(GenerateReportRequests1 request)
        {
            GenerateReportResponse1 response = new GenerateReportResponse1();
            List<GetReportsProperties1> dataList = new List<GetReportsProperties1>();
            List<GetReportsProperties1> dataList1 = new List<GetReportsProperties1>();
            ReportParamsProperties1 params_name = new ReportParamsProperties1();
            List<ReportPropertyNames1> propname = new List<ReportPropertyNames1>();
            List<string> PropertyTypes = new List<string>();
            List<string> urls = new List<string>();
            List<string> headerName = new List<string>();
            QueryProperties1 query_prp = new QueryProperties1();
            List<ReportChartProperties1> chartlist = new List<ReportChartProperties1>();
            string query = "";

            string result = "";
            string result1 = "";
            try
            {

                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }

                query = "select t.report_parm1,t.report_parm2,t.report_parm22,t.report_parm3,t.report_parm41,t.report_parm42,t.report_parm5,t.chart_type from lms_los.tbl_report_master t where t.report_id=" + request.reportId + " and t.firm_id=" + request.firmId + " and t.product_id=" + request.productId + "";
                params_name = objDbConnectionHandler.GetRecord<ReportParamsProperties1>(query, DbConnectionHandler.SQLMode.Query, null);

                query = "select t.query,t.header,t.url,t.url_params Url_Params,l.link_fields,t.x_param,t.y_param,t.FOOTER from lms_los.tbl_report_dtl t,lms_los.tbl_report_linkfields l where t.report_id=l.report_id and t.level_no=l.level_no and t.report_id=" + request.reportId + " and t.type='" + request.type + "' and t.comboid is null and t.level_no=0  and t.product_id=" + request.productId + "   and t.firm_id=" + request.firmId + "";
                query_prp = objDbConnectionHandler.GetRecord<QueryProperties1>(query, DbConnectionHandler.SQLMode.Query, null);
                if (params_name != null)
                {
                    result = query_prp.query;
                    result = result.Replace(":r1", request.param1).Replace(":r21", '\'' + Convert.ToDateTime(request.param2).ToString("dd/MMM/yyyy") + '\'').Replace(":r22", '\'' + Convert.ToDateTime(request.param3).ToString("dd/MMM/yyyy") + '\'');
                    result = result.Replace(":d1", request.firmId.ToString()).Replace(":d2", request.userId).Replace(":d3", request.productId.ToString());
                    if (params_name.report_parm3 != null)
                    {
                        // string param3 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=2", DbConnectionHandler.SQLMode.Query, null);
                        result += "and " + params_name.report_parm3 + "='" + request.param4 + "'";
                    }
                    if (params_name.report_parm5 != null)
                    {
                        //string param5 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=3", DbConnectionHandler.SQLMode.Query, null);
                        result += "and " + params_name.report_parm5 + "='" + request.param5 + "'";
                    }
                    if (params_name.report_parm41 != null & params_name.report_parm42 != null)
                    {
                        result = result.Replace(":r31", '\'' + Convert.ToDateTime(request.param6).ToString("dd/MMM/yyyy") + '\'').Replace(":r32", '\'' + Convert.ToDateTime(request.param7).ToString("dd/MMM/yyyy") + '\'');

                    }
                    List<string> excuter = new List<string>();
                    excuter = objDbConnectionHandler.GetRecords<string>(result, DbConnectionHandler.SQLMode.Query, null);

                    foreach (var items in excuter)
                    {
                        dataList.Add(new GetReportsProperties1 { resultset = items });
                    }


                    result1 = query_prp.footer;
                    if (result1 != null)
                    {
                        result1 = result1.Replace(":r1", request.param1).Replace(":r21", '\'' + Convert.ToDateTime(request.param2).ToString("dd/MMM/yyyy") + '\'').Replace(":r22", '\'' + Convert.ToDateTime(request.param3).ToString("dd/MMM/yyyy") + '\'');
                        result1 = result1.Replace(":d1", request.firmId.ToString()).Replace(":d2", request.userId).Replace(":d3", request.productId.ToString());
                        if (params_name.report_parm3 != null)
                        {
                            // string param3 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=2", DbConnectionHandler.SQLMode.Query, null);
                            result1 += "and " + params_name.report_parm3 + "='" + request.param4 + "'";
                        }
                        if (params_name.report_parm5 != null)
                        {
                            //string param5 = objDbConnectionHandler.GetRecord<string>("select t.query from tbl_report_dtl t where t.report_id=3", DbConnectionHandler.SQLMode.Query, null);
                            result1 += "and " + params_name.report_parm5 + "='" + request.param5 + "'";
                        }
                        if (params_name.report_parm41 != null & params_name.report_parm42 != null)
                        {
                            result1 = result.Replace(":r31", '\'' + Convert.ToDateTime(request.param6).ToString("dd/MMM/yyyy") + '\'').Replace(":r32", '\'' + Convert.ToDateTime(request.param7).ToString("dd/MMM/yyyy") + '\'');

                        }
                        List<string> excuter1 = new List<string>();
                        excuter1 = objDbConnectionHandler.GetRecords<string>(result1, DbConnectionHandler.SQLMode.Query, null);

                        foreach (var items in excuter1)
                        {
                            dataList1.Add(new GetReportsProperties1 { resultset1 = items });
                        }
                    }


                    List<string> rptexecuter = new List<string>();
                    query = "select t.report_id,t.chart_type,t.head,t.xaxis_param,FIELD1,FIELD2,FIELD3,FIELD4,FIELD5,LEVEL_NO,t.head_id from lms_los.tbl_report_chart_details t where t.report_id = " + request.reportId + " and t.firm_id = " + request.firmId + " and t.product_id = " + request.productId + " and t.level_no=0";
                    chartlist = objDbConnectionHandler.GetRecords<ReportChartProperties1>(query, DbConnectionHandler.SQLMode.Query, null);


                    string links = "select t.link_fields from lms_los.tbl_report_linkfields t where t.report_id=" + request.reportId + " and t.level_no=0  and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                    string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                    if (dataList.Count > 0)
                    {

                        //   urls.Add("api/v1/LoanParameters/CustomerInfo?ApplicationId=");
                        response.header = query_prp.header;
                        response.Urls = query_prp.url;
                        response.Url_Params = query_prp.Url_Params;
                        response.link_fields = linkfields;
                        response.ChartType = params_name.chart_type;
                        response.resulset = dataList;
                        response.resulset1 = dataList1;
                        response.x_param = query_prp.x_param;
                        response.y_param = query_prp.y_param;
                        response.chartdata = chartlist;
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

        public GenerateReportResponse1 getDrilldows1(DrilldownReportsRequest1 request)
        {
            GenerateReportResponse1 response = new GenerateReportResponse1();
            QueryProperties1 queryprop = new QueryProperties1();
            List<GetReportsProperties1> dataList = new List<GetReportsProperties1>();
            List<ReportChartProperties1> chartlist = new List<ReportChartProperties1>();
            List<GetReportsProperties1> dataList1 = new List<GetReportsProperties1>();

            string query = "";
            string query1 = "";
            try
            {
                if (request.productId == 0) { request.productId = 69; }
                if (request.firmId == 0) { request.firmId = 1; }


                query = "select t.query,t.header,t.url, t.url_params,t.x_param,t.y_param,t.FOOTER  from lms_los.tbl_report_dtl t  where t.report_id=" + request.report_id + "  and t.level_no=" + request.level_no + " and t.link_field='" + request.link_field + "' and t.type='" + request.type + "' and t.comboid is null  and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                queryprop = objDbConnectionHandler.GetRecord<QueryProperties1>(query, DbConnectionHandler.SQLMode.Query, null);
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
                    dataList.Add(new GetReportsProperties1 { resultset = items });
                }

                query1 = queryprop.footer;
                if (query1 != null)
                {
                    if (request.parms != null)
                    {
                        string[] parameters = request.parms.Split('*');

                        for (int i = 0; i <= parameters.Count() - 1; i++)
                        {


                            if (parameters[i].Contains("||") == true)
                            {
                                string[] dates = parameters[i].Split("||");
                                if (dates.Count() > 0)
                                {
                                    query1 = query1.Replace(":d1", '\'' + Convert.ToDateTime(dates[0]).ToString("dd/MMM/yyyy") + '\'').Replace(":d2", '\'' + Convert.ToDateTime(dates[1]).ToString("dd/MMM/yyyy") + '\'');
                                    query1 = query1.Replace(":d3", '\'' + Convert.ToDateTime(dates[0]).ToString("dd/MMM/yyyy") + '\'').Replace(":d4", '\'' + Convert.ToDateTime(dates[1]).ToString("dd/MMM/yyyy") + '\'');
                                }

                            }
                            else
                            {
                                query1 = query1.Replace(":r" + i + 1 + "", parameters[i]);
                            }


                            //}


                        }

                    }
                    if (request.link_value != null)
                    {
                        query1 = query1.Replace(":l1", request.link_value);
                    }
                    List<string> excuter1 = new List<string>();
                    excuter1 = objDbConnectionHandler.GetRecords<string>(query1, DbConnectionHandler.SQLMode.Query, null);

                    foreach (var items in excuter1)
                    {
                        dataList1.Add(new GetReportsProperties1 { resultset1 = items });
                    }
                }

                string links = "select t.link_fields from lms_los.tbl_report_linkfields t where t.report_id=" + request.report_id + " and t.level_no=" + request.level_no + "  and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                string linkfields = objDbConnectionHandler.GetRecord<string>(links, DbConnectionHandler.SQLMode.Query, null);
                string chklevel = "select max(t.level_no) from lms_los.tbl_report_dtl t where t.report_id=" + request.report_id + " and t.product_id=" + request.productId + " and t.firm_id=" + request.firmId + "";
                int lastlevelchk = objDbConnectionHandler.GetRecord<int>(chklevel, DbConnectionHandler.SQLMode.Query, null);
                if (lastlevelchk == Convert.ToInt32(request.level_no))
                {
                    response.last_level = 1;
                }
                else
                {
                    response.last_level = 0;
                }

                List<string> rptexecuter = new List<string>();
                query = "select t.report_id,t.chart_type,t.head,t.xaxis_param,FIELD1,FIELD2,FIELD3,FIELD4,FIELD5,LEVEL_NO,t.head_id from lms_los.tbl_report_chart_details t where t.report_id = " + request.report_id + " and t.firm_id = " + request.firmId + " and t.product_id = " + request.productId + " and t.level_no='" + request.level_no + "'";
                chartlist = objDbConnectionHandler.GetRecords<ReportChartProperties1>(query, DbConnectionHandler.SQLMode.Query, null);

                response.header = queryprop.header;
                response.Urls = queryprop.url;
                response.Url_Params = queryprop.Url_Params;
                response.link_fields = linkfields;
                response.resulset = dataList;
                response.resulset1 = dataList1;
                response.x_param = queryprop.x_param;
                response.y_param = queryprop.y_param;
                response.chartdata = chartlist;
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
    }
}
