using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class ReportDetailsRequest
    {

    }
    public class DataByIdrequest
    {
        public string type { get; set; }
        public string report_id { get; set; }
    //    public string subreport_id { get; set; }
        public string parms { get; set; }
    }



    public class DrilldownReportsRequest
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


    public class GenerateReportRequests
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

        public int productId { get; set; }
        public int firmId { get; set; }

    }

    public class GetNewDataReportRequest
    {
        [Required(ErrorMessage = "reportId is required")]
        public int reportId { get; set; }
        public int DtlreportId { get; set; }
        public string loan_id { get; set; }
        public string type { get; set; }

       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
       // [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int FirmID { get; set; }


       // [Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.Product)]
        [JsonProperty("ProductId")]
        public int ProductId { get; set; }
    }

    public class ComboFillRequest
    {
        public int combo_id { get; set; }
        public int report_id { get; set; }
        public int flag { get; set; }// 1 if 1st combo and 2nd combo depends 
        public string id { get; set; }

        public int productId { get; set; }
        public int firmId { get; set; }
    }


    public class getReportDetailsRequest
    {
        public int productId { get; set; }
        public int firmId { get; set; }
    }
}
