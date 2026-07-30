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
    public class EnachBulkUploadRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }

        public List<EnachBulk> custdetails { get; set; }
    }
    public class EnachBulk
    {
        public string Mandate_ID { get; set; }
        public string Customer_Name { get; set; }
        public string Loan_Id { get; set; }
        public decimal Installment_Amount { get; set; }
        public string transaction_type { get; set; }
        public decimal Interest_Amount { get; set; }
        public decimal Late_Fee { get; set; }
        public string Due_Date { get; set; }

    }
    public class EnachDuplicationRequest
    {

        public string mandate { get; set; }

    }

    public class EnachDuplicationRequestinsert
    {
        public string userid { get; set; }

        public List<Enachdupli> EnachDuplica { get; set; }

    }

    public class Enachdupli
    {
        public string mandate { get; set; }

        public decimal amount { get; set; }
        public string paymenttype { get; set; }

        public string remarks { get; set; }
        public string due_date { get; set; }
        public string loan_id { get; set; }




    }
    public class EnachDuplicationReportRequest
    {
        public string fromDate { get; set; }

        public string toDate { get; set; }



    }
}
