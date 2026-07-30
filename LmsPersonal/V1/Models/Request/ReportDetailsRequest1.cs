using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class ReportDetailsRequest1
    {
    }
    public class ComboFillRequest1
    {
        public int combo_id { get; set; }
        public int report_id { get; set; }
        public int flag { get; set; }// 1 if 1st combo and 2nd combo depends 
        public string id { get; set; }
        public int productId { get; set; }
        public int firmId { get; set; }
    }
    public class GenerateReportRequests1
    {
        [Required(ErrorMessage = "reportId is required")]


        public int reportId { get; set; }
        public string type { get; set; }
        public string param1 { get; set; }
        public string param2 { get; set; }
        public string param3 { get; set; }
        public string param4 { get; set; }
        public string param5 { get; set; }

        public string param6 { get; set; }
        public string param7 { get; set; }
        public int firmId { get; set; }
        public int productId { get; set; }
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
        public int productId { get; set; }
        public int firmId { get; set; }
    }
}
