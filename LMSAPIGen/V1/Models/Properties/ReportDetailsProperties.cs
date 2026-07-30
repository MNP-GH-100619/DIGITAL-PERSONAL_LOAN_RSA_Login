using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class ReportDetailsProperties
    {
        public string loan_id { get; set; }
        public string application_id { get; set; }
        public DateTime loan_date { get; set; }
        public string customer_id { get; set; }
        public string customer_name { get; set; }
        public string scheme_id { get; set; }
        public string loan_amount { get; set; }
    }


    public class ReportsDetailsProperties
    {
        [JsonProperty("REPORTID")]
        public int REPORT_ID { get; set; }
        [JsonProperty("REPORTNAME")]
        public string REPORT_NAME { get; set; }
        [JsonProperty("REPORTPARM1")]
        public string REPORT_PARM1 { get; set; }
        [JsonProperty("REPORTPARM2")]
        public string REPORT_PARM2 { get; set; }
        [JsonProperty("REPORTPARM22")]
        public string REPORT_PARM22 { get; set; }
        [JsonProperty("REPORTPARM3")]
        public string REPORT_PARM3 { get; set; }
        [JsonProperty("REPORTPARM41")]
        public string REPORT_PARM41 { get; set; }
        [JsonProperty("REPORTPARM42")]
        public string REPORT_PARM42 { get; set; }
        [JsonProperty("REPORTPARM5")]
        public string REPORT_PARM5 { get; set; }
        [JsonProperty("STATUS")]
        public int STATUS { get; set; }
        [JsonProperty("UPDATEDDATE")]
        public string UPDATED_DATE { get; set; }
    }



    public class ReportPropertyNames
    {
        public string Header { get; set; }
        public string PropertyName { get; set; }
        public string PropertyType { get; set; }

    }

    //public class UrlPeoperties
    // {
    //     public string Url { get; set; }
    // }

    public class DataByIdProperties
    {
        public string loan_id { get; set; }
        public string installment_no { get; set; }
        public string installment_amount { get; set; }
        public string interest_amount { get; set; }
        public string closing_balance { get; set; }

    }


    public class GetReportsProperties
    {
        public string resultset { get; set; }
    }

    public class QueryProperties
    {
        public string query { get; set; }
        public string header { get; set; }
        public string url { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public string x_param { get; set; }
        public string y_param { get; set; }
        // public string parameters { get; set; }
    }

    public class QueryNewReportProperties
    {
        public string query { get; set; }
        public string header { get; set; }
        public string url { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public string view_model { get; set; }
        public string main_header { get; set; }
        public string align_status { get; set; }
        public int sub_rpt_id { get; set; }
        public string Style_Format { get; set; }
        public int querry_format { get; set; }
        public int report_dtl_id { get; set; }
        // public string parameters { get; set; }
    }

    public class ReportParamsProperties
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


    public class ComboFillProperties
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

}
