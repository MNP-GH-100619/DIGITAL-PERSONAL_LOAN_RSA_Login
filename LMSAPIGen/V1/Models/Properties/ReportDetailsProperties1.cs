using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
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
}
