using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Request
{
   
    public class BulkUploadRequest
    {
       

    }
    public class CustomerUploadRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }

        public List<CustomerBulk> custdetails { get; set; }
    }
   
    public class CustomerBulk
    {
        //[RegularExpression("^[0-9]+$", ErrorMessage = Invalid.Customer)]
        public string CustomerID { get; set; }
        //[RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Please use valid CustomerName")]
        public string CustomerName { get; set; }
        public string CsmName { get; set; }
        public string EmpCode { get; set; }
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Eligibility Amount")]
        public decimal EligibilityAmount { get; set; }
        public string RECORD_NUMBER { get; set; }
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Interest Rate")]
        public decimal InterestRate { get; set; }
        //[RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "Please use valid CustomerCategory")]
        public string CustomerCategory { get; set; }
        public int BureauScore { get; set; }
        public decimal CurrentEMI { get; set; }
        public string EligibilityupdatedDate { get; set; }
        public decimal EstimatedIncome { get; set; }
        public int TENURE { get; set; }
        public string CUSTOMERPROFILE { get; set; }
        public string teamleader { get; set; }
        public decimal proccessingfee { get; set; }
        public string beauroname { get; set; }
    }
    public class getCustomerLoanUploadApprovalRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }

    }
    public class getCustomerLoanUploadRequest
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
       
    }
    public class CustomerUploadAddRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Invalid Firm ID")]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }

        public string userId { get; set; }
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.branchID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, 9999, ErrorMessage = Invalid.branchID)]
        public int branchId { get; set; }

        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
    }
    public class CollectionBulkRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]
        [JsonProperty("FirmID")]
        public int firmId { get; set; }
        public string userId { get; set; }
        public int branchId { get; set; }
        public int paymentmodeId { get; set; }
        public int ledgerId { get; set; }
        public int subledgerId { get; set; }
        public List<BulkCollection> collections { get; set; }
        public string valueDt { get; set; }
        public string InstrumentReferenceNumber { get; set; }
        public string ExcelName { get; set; }

    }
    public class BulkCollection
    {
        public string loanId { get; set; }
        public string custId { get; set; }
        public decimal collAmt { get; set; }
        public string ReceiptNo { get; set; }
        public string LoanAccountNumber { get; set; }
        public string PaymentMode { get; set; }
        public string ReceiptPurpose { get; set; }
        public string Status { get; set; }
        public string BounceCancelReason { get; set; }
        public string BounceCancelDate { get; set; }
        public string Remarks { get; set; }
        public string DEPOSITDATE { get; set; }
        public string RECORDNO { get; set; }
        public string TRANSACTIONDATE { get; set; }
        public string ACCNO { get; set; }
        public string InstrumentReferenceNumber { get; set; }
    }
}
