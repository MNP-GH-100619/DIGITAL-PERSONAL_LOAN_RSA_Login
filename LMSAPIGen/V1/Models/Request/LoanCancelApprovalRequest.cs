using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;

namespace LMSAPIGen.V1.Models.Request
{
    public class LoanCancelApprovalRequest
    {
       // [Required(ErrorMessage = "Loan ID is required")]
        [JsonProperty("LoanID")]
        public String LOAN_ID { get; set; }

       // [Required(ErrorMessage = "Firm ID is required")]
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

       // [Required(ErrorMessage = "Branch ID is required")]
        [JsonProperty("BranchID")]
        public int Branch_ID { get; set; }

      //  [Required(ErrorMessage = "Customer ID is required")]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

       // [Required(ErrorMessage = "UserId is required")]
        [JsonProperty("Approved_By")]
        public string Approved_By { get; set; }

       // [Required(ErrorMessage = "Comment is required")]
        [JsonProperty("Comment")]
        public string Comment { get; set; }

       // [Required(ErrorMessage = "Status is required")]
        [JsonProperty("Status")]
        public string Status { get; set; }
    }
}
