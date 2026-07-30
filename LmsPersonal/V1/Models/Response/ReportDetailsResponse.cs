
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPI.V1.Models.Response
{
    public class ReportDetailsResponse:BaseResponse
    {
        public List<ReportDetailsProperties> resultset { get; set; }
        public List<ReportPropertyNames> PropertyTypes { get; set; }
        public List<string> Urls { get; set; }
    }

    public class ReportsDetailsResponse : BaseResponse
    {
        public List<ReportsDetailsProperties> reportDetailsList { get; set; }
    }
    public class ReportDetailsByID:BaseResponse
    {
        
        public List<DataByIdProperties> resultset { get; set; }
        public List<ReportPropertyNames> PropertyTypes { get; set; }
        public List<string> Urls { get; set; }
    }
    public class GenerateReportResponse : BaseResponse
    {
        public List<GetReportsProperties> resulset { get; set; }
        public string header { get; set; }
        public string Urls { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public int last_level { get; set; }
        public string ChartType { get; set; }
        public string x_param { get; set; }
        public string y_param { get; set; }

    }
    public class GenerateNewReportResponse : BaseResponse
    {
        public List<GetReportsProperties> resulset { get; set; }
        public List<string> paragraph { get; set; }
        public string header { get; set; }
        public string Urls { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public int last_level { get; set; }
        public string view_model  { get; set; }
        public string main_header { get; set; }
        public string align_status { get; set; }
        public int sub_rpt_id { get; set; }
        public string Style_Format { get; set; }
        public string DisplayImage { get; set; }
        public string buttonHeader { get; set; }
        public string ChartType { get; set; }
    }




    public class ComboFillResponse : BaseResponse
    {
        public List<ComboFillProperties> resultset { get; set; }
    }



    public class GenerateAllReportResponse : BaseResponse
    {
        public List<GetReportsProperties> resulset { get; set; }
        public List<string> paragraph { get; set; }
        public List<string> header { get; set; }
        public List<string> Urls { get; set; }
        public List<string> Url_Params { get; set; }
        public string link_fields { get; set; }
        public int last_level { get; set; }
        public List<string> view_model { get; set; }
        public List<string> main_header { get; set; }
        public List<string> align_status { get; set; }
        public List<string> sub_rpt_id { get; set; }
        public string Style_Format { get; set; }
        public string DisplayImage { get; set; }
        public string buttonHeader { get; set; }
        public string ChartType { get; set; }
    }

}

