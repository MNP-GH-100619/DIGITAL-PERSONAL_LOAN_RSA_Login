using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class ReportDetailsProperties1
    {
    }
    public class ComboFillProperties1
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class GetReportsProperties1
    {
        public string resultset { get; set; }
        public string resultset1 { get; set; }
    }
    public class ReportChartProperties1
    {
        public int REPORT_ID { get; set; }
        public string chart_type { get; set; }
        public string head { get; set; }
        public string xaxis_param { get; set; }
        public string FIELD1 { get; set; }
        public string FIELD2 { get; set; }
        public string FIELD3 { get; set; }
        public string FIELD4 { get; set; }
        public string FIELD5 { get; set; }
        public int level_no { get; set; }
        public int head_id { get; set; }
    }
    public class ReportParamsProperties1
    {
        public string report_parm1 { get; set; }
        public string report_parm2 { get; set; }
        public string report_parm22 { get; set; }
        public string report_parm3 { get; set; }
        public string report_parm41 { get; set; }
        public string report_parm42 { get; set; }
        public string report_parm5 { get; set; }
        public string chart_type { get; set; }

    }
    public class ReportPropertyNames1
    {
        public string Header { get; set; }
        public string PropertyName { get; set; }
        public string PropertyType { get; set; }

    }
    public class QueryProperties1
    {
        public string query { get; set; }
        public string header { get; set; }
        public string url { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public string x_param { get; set; }
        public string y_param { get; set; }
        public string footer { get; set; }
        // public string parameters { get; set; }
    }
}
