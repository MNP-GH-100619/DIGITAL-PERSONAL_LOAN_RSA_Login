using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class SMSDataRequest
    {
        //[Required(ErrorMessage = "Firm id is required")]
        //[Range(0, 999, ErrorMessage = "Please use a valid firm id")]
        public int FirmId { get; set; }
        //[Required(ErrorMessage = "Mobile no is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = "Please use a valid mobile no")]
        public string MobileNo { get; set; }

        //[Required(ErrorMessage = "SMS id is required")]
       // [Range(0, 999, ErrorMessage = "Please use a valid sms id")]
        public int SMSId { get; set; }
     //   [Required(ErrorMessage = "CustomerID is required")]
       // [RegularExpression("^[0-9]+$", ErrorMessage = "Please use a valid CustomerID")]
        public string CustomerID { get; set; }
      //  [Required(ErrorMessage = "Customer Name is required")]
        public string CustomerName { get; set; }
       // [Required(ErrorMessage = "Loan ID is required")]
        public string LoanID { get; set; }
       // [Required(ErrorMessage = "Tra date is required")]
        public string TraDt { get; set; }
      //  [Required(ErrorMessage = "Amount is required")]
        public Decimal Amount { get; set; }

    }
}
