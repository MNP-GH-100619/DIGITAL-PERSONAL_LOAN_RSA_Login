using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Properties
{
    public class BulkUploadProperties
    {       
    }
    public class CustomerUploadProperties
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CustomerID")]
        public string Cust_ID { get; set; }
        [JsonProperty("CustomerName")]
        public string Customer_Name { get; set; }
        public string csm_name { get; set; }
        public string emp_code { get; set; }

        [JsonProperty("CustomerCategory")]
        public string Customer_Category { get; set; }
        [JsonProperty("EligibilityAmount")]
        public string Eligibility_Amount { get; set; }
        [JsonProperty("InterestRate")]
        public string Interest_Rate { get; set; }
        [JsonProperty("EnterBy")]
        public string ENTER_BY { get; set; }
        [JsonProperty("EnterDate")]
        public string ENTER_DATE { get; set; }
        [JsonProperty("RecordNo")]
        public string RECORD_NUMBER { get; set; }
        public int bureau_score { get; set; }
        public decimal current_emi { get; set; }
        public string eligibility_updated_date { get; set; }
        public decimal estimated_income { get; set; }
        public int tenure { get; set; }
        public string customer_profile { get; set; }
        [JsonProperty("StatusId")]
        public int STATUS_ID { get; set; }
    }
    public class CollectionBulkProperties
    {
        [JsonProperty("ExcelId")]
        public int EXCEL_ID { get; set; }
        [JsonProperty("FirmId")]
        public int FIRM_ID { get; set; }
        [JsonProperty("BranchId")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CustId")]
        public string CUST_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }
        [JsonProperty("TransId")]
        public int trans_id { get; set; }

        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }
        [JsonProperty("PaymentDtl")]
        public string PAYMENT_DTL { get; set; }
        [JsonProperty("EnterBY")]
        public string ENTER_BY { get; set; }
        [JsonProperty("EnterDate")]
        public string ENTER_DATE { get; set; }
        [JsonProperty("instrumentReference")]
        public string INSTRUMENTREFERENCE { get; set; }
        [JsonProperty("RecieptNo")]
        public string RECEIPTNO { get; set; }
        [JsonProperty("LoanAccNo")]
        public string LOANACCOUNTNUMBER { get; set; }
        [JsonProperty("PaymentMode")]
        public string PAYMENTMODE { get; set; }
        [JsonProperty("RecieptPurpose")]
        public string RECEIPTPURPOSE { get; set; }
        [JsonProperty("Status")]
        public string STATUS { get; set; }
        [JsonProperty("BounceCancelReason")]
        public string BOUNCECANCELREASON { get; set; }
        [JsonProperty("BounceCancelDate")]
        public string BOUNCECANCELDATE { get; set; }
        [JsonProperty("Remarks")]
        public string REMARKS { get; set; }
        [JsonProperty("DepositDate")]
        public string DEPOSITDATE { get; set; }
        [JsonProperty("RecordNo")]
        public string RECORDNO { get; set; }
        [JsonProperty("TransactionDate")]
        public string TRANSACTIONDATE { get; set; }
        [JsonProperty("AccNo")]
        public string ACCNUMBER { get; set; }
        [JsonProperty("StatusId")]
        public int STATUS_ID { get; set; }
        [JsonProperty("ReasonForFail")]
        public string EXCEPTION_REMARKS { get; set; }
    }
}
