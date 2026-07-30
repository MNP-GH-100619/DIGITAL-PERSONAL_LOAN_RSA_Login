using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class ReportsRequest1
    {
    }
    public class GetReportRequest1
    {
        //[Required(ErrorMessage = "FirmId is required")]
        public string FirmID { get; set; }

       // [Required(ErrorMessage = "User ID is required")]
        public string UserID { get; set; }

       // [Required(ErrorMessage = "Product id is required")]
        public string ProductID { get; set; }

    }
}
