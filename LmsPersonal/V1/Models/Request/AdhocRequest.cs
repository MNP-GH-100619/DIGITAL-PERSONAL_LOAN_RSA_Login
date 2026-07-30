using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.Models.Request
{
    public class AdhocRequest
    {
        [Required(ErrorMessage = "Loan ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("LoanID")]
        public int Loan_Id { get; set; }

        [Required(ErrorMessage = "User ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid loan id")]
        [JsonProperty("UserID")]
        public int User_Id { get; set; }

        [Required(ErrorMessage = "input data details is required")]
        [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("InputData")]
        public string Input_Data { get; set; }

        [Required]
        [JsonProperty("InputCnt")]
        public int Input_cnt { get; set; }
    }
    public class AdhocChargeRequest
    {
        [Required(ErrorMessage = "Firm ID is required")]
        [Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid firm id")]
        [JsonProperty("FirmID")]
        public int Firm_Id { get; set; }

        [Required]
        [JsonProperty("StatusID")]
        public int Status_Id { get; set; }

        [Required]
        [JsonProperty("ProductID")]
        public int Product_Id { get; set; }



    }
}
