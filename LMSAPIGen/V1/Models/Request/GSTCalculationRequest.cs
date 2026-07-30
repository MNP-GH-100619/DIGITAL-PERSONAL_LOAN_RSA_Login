using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class GSTCalculationRequest
    {
       // [Required(ErrorMessage = "CustomerId is required")]
        public string CustId { get; set; }

       // [Required(ErrorMessage = "Paymod is required")]
        public string paymode { get; set; }

       // [Required(ErrorMessage = "Amount is required")]
        public string Amount
        {
            get; set;
        }
    }

    public class GSTCalculationRequest1
    {
        // [Required(ErrorMessage = "CustomerId is required")]
        public long CustId { get; set; }

        // [Required(ErrorMessage = "Paymod is required")]
        public string paymode { get; set; }

        // [Required(ErrorMessage = "Amount is required")]
        public long Amount
        {
            get; set;
        }
    }
}
