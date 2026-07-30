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
    public class CombinedAPIRequest
    {
        #region Declaration
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(14, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }

        //[Required(ErrorMessage = "Loan Amount is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Loan Amount")]
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }

        //[Required(ErrorMessage = "Scheme ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid scheme id")]
        [JsonProperty("SchemeID")]
        public int SCHEME_ID { get; set; }

        //[Required(ErrorMessage = "Type ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = "Please use valid type id")]
        [JsonProperty("TypeID")]
        public int TYPE_ID { get; set; }

        //[Required(ErrorMessage = "Interest Rate is required")]
        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Interest Rate")]
        [JsonProperty("InterestRate")]
        public decimal INTEREST_RATE { get; set; }

        //[Required(ErrorMessage = "Scheme details is required")]
        //  [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Scheme details")]
       // [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("SchemeDtls")]
        public string SCHEME_DTLS { get; set; }

        //[Required(ErrorMessage = "Payment details is required")]
        //   [RegularExpression(Constants.Strings.alphaNumericFormat, ErrorMessage = "Please use valid Payment details")]
       // [StringLength(4000, ErrorMessage = Invalid.validName)]
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTL { get; set; }
        #endregion

        //----------------------------------------------------------------------------------------------------------------------------------

        [JsonProperty("loanId")]
        //[Required(ErrorMessage = "loanId is required")]
        public string loanId { get; set; }

        [JsonProperty("documentId")]
        //[Required(ErrorMessage = "documentId is required")]
        public string documentId { get; set; }

        [JsonProperty("ip_address")]
        //[Required(ErrorMessage = "ip_address is required")]
        public string ip_address { get; set; }

        [JsonProperty("agreementType")]
        // [Required(ErrorMessage = "documentId is required")]
        public string agreementType { get; set; }

        //----------------------------------------------------------------------------------------------------------------------
        #region Declaration

        [JsonProperty("ApplicationID")]
        public int Applicationid { get; set; }


        [JsonProperty("LoanID")]
        public int LOAN_ID { get; set; }


      //  [Required(ErrorMessage = "Customer id is required")]
        [JsonProperty("CustomerID")]
        public string CUSTOMERID { get; set; }


        [JsonProperty("CUSTOMERDOB")]
        public DateTime CUSTOMERDOB { get; set; }



        [JsonProperty("NomineeName")]
        public string NOMINEENAME { get; set; }


        [JsonProperty("NomineeRelation")]
        public Int32 NOMINEERELATION { get; set; }


        [JsonProperty("NomineeDOB")]
        public DateTime NOMINEEDOB { get; set; }


        [JsonProperty("NomineeGender")]
        public Int32 NOMINEEGENDER { get; set; }


        [JsonProperty("GuardianName")]
        public string GUARDIANNAME { get; set; }


        [JsonProperty("GuardianRelation")]
        public Int32 GUARDIAN_RELATION { get; set; }


        [JsonProperty("GuardianPhone")]
        public string GUARDIAN_PHONE { get; set; }


        [JsonProperty("GuardianDOB")]
        public DateTime GUARDIAN_DOB { get; set; }


        [JsonProperty("InsuranceNo")]
        public string INSURANCE_NO { get; set; }

        [JsonProperty("NomineeAddress")]
        public string NomineeAddress { get; set; }

        [JsonProperty("NomineePinCode")]
        public string NomineePinCode { get; set; }


        //[RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Insurance Amount")]
        [JsonProperty("InsuranceAmt")]
        public decimal INSURANCE_AMOUNT { get; set; }


       // [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid GST Amount")]
        [JsonProperty("GstAmount")]
        public decimal GST_AMOUNT { get; set; }

        [JsonProperty("FatherName")]
        public string FatherName { get; set; }


        [JsonProperty("Address")]
        public string Address { get; set; }

        [JsonProperty("CustPin")]
        public string CustPin { get; set; }

        [JsonProperty("LandMark")]
        public string LandMark { get; set; }

        [JsonProperty("HomeDistance")]
        public string HomeDistance { get; set; }

        [JsonProperty("HouseCategory")]
        public string HouseCategory { get; set; }

        [JsonProperty("EmploymentSector")]
        public string EmploymentSector { get; set; }

        [JsonProperty("EmploymentCategory")]
        public string EmploymentCategory { get; set; }

        [JsonProperty("JobTitle")]
        public string JobTitle { get; set; }

        [JsonProperty("CompanyName")]
        public string CompanyName { get; set; }

        [JsonProperty("OfficeContact")]
        public string OfficeContact { get; set; }

        [JsonProperty("OfficeAddress")]
        public string OfficeAddress { get; set; }

        [JsonProperty("OfficePin")]
        public string OfficePin { get; set; }

        [JsonProperty("MonthlyIncome")]
        public string MonthlyIncome { get; set; }

        [JsonProperty("MonthlyFamilyIncome")]
        public string MonthlyFamilyIncome { get; set; }

        [JsonProperty("CustPan")]
        public string CustPan { get; set; }

        //public enachDebitRequest enachDebRequest { get; set; }

        #endregion
    }
    public class enachDebitRequest
    {
        public string debtor_account_name { get; set; }
        public string debtor_agent_code { get; set; }
        public string debtor_account_number { get; set; }
        public string date_first_collection { get; set; }
        public string frequency { get; set; }
        public string amount_maximum { get; set; }
        public string debtor_account_type { get; set; }
        public string reference1 { get; set; }
        public string date_final_collection { get; set; }
        public string amount_collection { get; set; }
        public string creditor_agent_code { get; set; }
        public string creditor_utility_code { get; set; }
        public string category_code { get; set; }
        public string debtor_email { get; set; }
        public string debtor_mobile { get; set; }
    }
    public class newCustPaymentRequest
    {
        public string type { get; set; }
        public enachDebitRequest nach_debit { get; set; }
    }

    public class eNachDataRequest
    {
        public string MandateCode { get; set; }
        public int ApplicationId { get; set; }
        public string MandateId { get; set; }
        public string McustId { get; set; }
        public string mbankId { get; set; }
        public int MandateType { get; set; }
        public string BankCode { get; set; }
        //public string RegisterDate { get; set; }
        //public string AcknowledgeDate { get; set; }
        //public int StatusId { get; set; }
        public string LoanNo { get; set; }
        public string RegisterBy { get; set; }
        public string CustomerId { get; set; }
        public int ProductId { get; set; }
        public decimal CollectionAmt { get; set; }
        public decimal MaximumAmt { get; set; }
        public string FirstDate { get; set; }
        public string Finaldate { get; set; }
        public string Frequency { get; set; }
        public string BankId { get; set; }
        public string bankAccNo { get; set; }
        public string IFSC { get; set; }
        public string CustomerName { get; set; }
        public int AccountType { get; set; }
        public string ContactNo { get; set; }
        public string EmailId { get; set; }

    }
    public class SmsRequest
    {
        public string clientID { get; set; }
        public int messageType { get; set; }
        public string receipientNo { get; set; }
        public string message { get; set; }
    }
}
