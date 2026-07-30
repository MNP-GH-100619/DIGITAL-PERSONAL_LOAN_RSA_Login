using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class ReportDetailsResponse1 : BaseResponse
    {
    }
    public class ComboFillResponse1 : BaseResponse
    {
        public List<ComboFillProperties1> resultset { get; set; }
    }
    public class GenerateReportResponse1 : BaseResponse
    {
        public List<GetReportsProperties1> resulset { get; set; }
        public string header { get; set; }
        public string Urls { get; set; }
        public string Url_Params { get; set; }
        public string link_fields { get; set; }
        public int last_level { get; set; }
        public string ChartType { get; set; }
        public string x_param { get; set; }
        public string y_param { get; set; }
        public List<ReportChartProperties1> chartdata { get; set; }
        public List<GetReportsProperties1> resulset1 { get; set; }

    }
}
