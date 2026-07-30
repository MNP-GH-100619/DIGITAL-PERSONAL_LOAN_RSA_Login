using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class ReportDetailsRequest1
    {
    }
    public class ComboFillRequest1
    {
        public string combo_id { get; set; }
        public string report_id { get; set; }
        public string flag { get; set; }// 1 if 1st combo and 2nd combo depends 
        public string id { get; set; }
        public string productId { get; set; }
        public string firmId { get; set; }
    }
    public class GenerateReportRequests1
    {
        [Required(ErrorMessage = "reportId is required")]


        public string reportId { get; set; }
        public string type { get; set; }
        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public string param4 { get; set; }
        public string param5 { get; set; }

        public string param6 { get; set; }
        public string param7 { get; set; }

        public string productId { get; set; }
        public string firmId { get; set; }
        public string userId { get; set; }
    }
    public class DrilldownReportsRequest1
    {
        public string type { get; set; }
        public string report_id { get; set; }
        public string level_no { get; set; }
        public string parms { get; set; }
        public string link_field { get; set; }
        public string link_value { get; set; }
        public string productId { get; set; }
        public string firmId { get; set; }
    }
}
