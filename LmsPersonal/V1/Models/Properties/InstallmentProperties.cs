using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class InstallmentProperties
    {
        [JsonProperty("LOAN_ID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("PRODUCT_ID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("INSTALLMENT_NO")]
        public int INSTALLMENT_NO { get; set; }
        [JsonProperty("DUE_DATE")]
        public DateTime DUE_DATE { get; set; }
        [JsonProperty("INSTALLMENT_AMOUNT")]
        public decimal INSTALLMENT_AMOUNT { get; set; }
        [JsonProperty("PRINCIPAL_AMOUNT")]
        public decimal PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("INTEREST_AMOUNT")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("CLOSING_BALANCE")]
        public decimal CLOSING_BALANCE { get; set; }
        [JsonProperty("DAYS")]
        public int DAYS { get; set; }
        [JsonProperty("EFFECTIVE_INTEREST_RATE")]
        public decimal EFFECTIVE_INTEREST_RATE { get; set; }
        [JsonProperty("PROCESSED_DATE")]
        public DateTime PROCESSED_DATE { get; set; }
        [JsonProperty("COLLECTED_AMOUNT")]
        public decimal COLLECTED_AMOUNT { get; set; }
        [JsonProperty("COLLECTION_BRANCH")]
        public int COLLECTION_BRANCH { get; set; }
        [JsonProperty("GRACE_DAYS")]
        public int GRACE_DAYS { get; set; }
        [JsonProperty("VAP_AMOUNT")]
        public decimal VAP_AMOUNT { get; set; }
        [JsonProperty("C_DUE_DATE")]
        public DateTime C_DUE_DATE { get; set; }
        [JsonProperty("SERVICE_AMOUNT")]
        public decimal SERVICE_AMOUNT { get; set; }
        [JsonProperty("A_DUE_DATE")]
        public DateTime A_DUE_DATE { get; set; }
        [JsonProperty("COLLECTED_DATE")]
        public DateTime COLLECTED_DATE { get; set; }
        [JsonProperty("FIRM_ID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("OPENING_BALANCE")]
        public decimal OPENING_BALANCE { get; set; }
        [JsonProperty("STATUS")]
        public int STATUS { get; set; }
        [JsonProperty("INTEREST_RCVD")]
        public decimal INTEREST_RCVD { get; set; }
        [JsonProperty("LATE_FEE")]
        public decimal LATE_FEE { get; set; }
        [JsonProperty("LATE_FEE_RCVD")]
        public decimal LATE_FEE_RCVD { get; set; }
        [JsonProperty("PRINCIPAL_RCVD")]
        public decimal PRINCIPAL_RCVD { get; set; }
        [JsonProperty("LATE_FEE_UPTO")]
        public DateTime LATE_FEE_UPTO { get; set; }
        [JsonProperty("ACTUAL_INTEREST")]
        public decimal ACTUAL_INTEREST { get; set; }
        [JsonProperty("BUCKET")]
        public int BUCKET { get; set; }
        [JsonProperty("MandateCode")]
        public string MANDATE_CODE { get; set; }
        [JsonProperty("CUSTOMER_ID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("CUSTOMER_NAME")]
        public string CUSTOMER_NAME { get; set; }
    }

    //-----------------------------------------get payment mode properties---------------------------------
    public class PaymentModeProperty
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("PaymentModeID")]
        public int PAYMENT_MODE_ID { get; set; }
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("LedgerID")]
        public int LEDGER_ID { get; set; }
        [JsonProperty("ClearanceMethod")]
        public int CLEARANCE_METHOD { get; set; }
        [JsonProperty("IsAutomatedPresentation")]
        public int IS_AUTOMATED_PRESENTATION { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
    }

    public class CommonMasterProperty
    {
        [JsonProperty("CommonDataID")]
        public int COMMON_DATA_ID { get; set; }
        [JsonProperty("CommonDataName")]
        public string COMMON_DATA_NAME { get; set; }
        [JsonProperty("Description")]
        public string DESCRIPTION { get; set; }
    }

    public class AccountSearchProperty
    {
        [JsonProperty("AccountNo")]
        public int ACCOUNT_NO { get; set; }
        [JsonProperty("AccountName")]
        public string ACCOUNT_NAME { get; set; }
    }

    //*******************************************Check bounce**********************************************
    //------------------------------get loan data----------------------------------------------------------
    public class InstallmentPendingProperty
    {
        [JsonProperty("InstallmentNo")]
        public int INSTALLMENT_NO { get; set; }

        [JsonProperty("DueDate")]
        public DateTime DUE_DATE { get; set; }
        [JsonProperty("InstallmentAmount")]
        public decimal INSTALLMENT_AMOUNT { get; set; }
        [JsonProperty("PrincipalAmount")]
        public decimal PRINCIPAL_AMOUNT { get; set; }
        [JsonProperty("InterestAmount")]
        public decimal INTEREST_AMOUNT { get; set; }
        [JsonProperty("ServiceAmount")]
        public decimal SERVICE_AMOUNT { get; set; }
        [JsonProperty("VAPAmount")]
        public decimal VAP_AMOUNT { get; set; }
        [JsonProperty("OverDue")]
        public decimal OVER_DUE { get; set; }
        [JsonProperty("CollectedAmount")]
        public decimal COLLECTED_AMOUNT { get; set; }
        [JsonProperty("NetDue")]
        public decimal NET_DUE { get; set; }
    }
    public class PendingCollectionProperties
    {
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }
    }
    public class PendingChargeProperties
    {
        [JsonProperty("ChargeDescription")]
        public string CHARGE_DESCRIPTION { get; set; }
        [JsonProperty("ChargeAmt")]
        public decimal CHARGE_AMT { get; set; }
        [JsonProperty("ChargeID")]
        public int CHARGE_ID { get; set; }
    }
    public class LoanOutstandingProperties
    {
        [JsonProperty("CustName")]
        public string CUST_NAME { get; set; }
        [JsonProperty("LoanAmt")]
        public decimal LOAN_AMT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("LoanBalance")]
        public decimal LOAN_BALANCE { get; set; }
        [JsonProperty("DebtorsBalance")]
        public decimal DEBTORS_BALANCE { get; set; }
        [JsonProperty("DueNo")]
        public int DUE_NO { get; set; }
        [JsonProperty("AdvanceAmt")]
        public decimal ADVANCE_AMT { get; set; }
        [JsonProperty("AmountPendingClearance")]
        public decimal AMOUNTPENDING_CLEARANCE { get; set; }
        [JsonProperty("ChargesPending")]
        public decimal CHARGES_PENDING { get; set; }
        [JsonProperty("ChargeReceived")]
        public decimal CHARGE_RECEIVED { get; set; }
        [JsonProperty("LateFeePending")]
        public decimal LATEFEE_PENDING { get; set; }
        [JsonProperty("LateFeeReceived")]
        public decimal LATEFEE_RECEIVED { get; set; }
        [JsonProperty("NoOfBounces")]
        public int NOOF_BOUNCES { get; set; }
        [JsonProperty("BounceChargePending")]
        public decimal BOUNCECHARGE_PENDING { get; set; }
        [JsonProperty("BounceChargeReceived")]
        public decimal BOUNCECHARGE_RECEIVED { get; set; }
        [JsonProperty("LoanClassification")]
        public string LOAN_CLASSIFICATION { get; set; }
        [JsonProperty("PreClosureCharges")]
        public decimal PRE_CLOSURE_CHARGES { get; set; }
        [JsonProperty("SettlementValue")]
        public decimal SETTLEMENT_VALUE { get; set; }
        [JsonProperty("SettlementStatus")]
        public int SETTLEMENT_STATUS { get; set; }
    }
    public class LoanSearchProperty
    {


        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("LoanId")]
        public string LOAN_ID { get; set; }

        [JsonProperty("CustomerID")]
        public string CUSTOMER_ID { get; set; }

        [JsonProperty("CustomerName")]
        public string CUSTOMER_NAME { get; set; }
        [JsonProperty("PrimaryPhone")]
        public string PRIMARY_PHONE { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal LOAN_AMOUNT { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime LOAN_DATE { get; set; }
        [JsonProperty("Classification")]
        public string CLASSIFICATION { get; set; }
        [JsonProperty("BranchName")]
        public string BRANCH_NAME { get; set; }
    }
    public class SubAccountSearchProperty
    {
        [JsonProperty("AccountNo")]
        public int ACCOUNT_NO { get; set; }
        [JsonProperty("AccountName")]
        public string ACCOUNT_NAME { get; set; }
    }

    //------------------------------instrument realisation-----------------------------------------------
    public class PendingClearanceProperty
    {
        [JsonProperty("PaymentMode")]
        public string PAYMENT_MODE { get; set; }
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("LoanID")]
        public string LOAN_ID { get; set; }
        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }
        [JsonProperty("CollectionID")]
        public int COLLECTION_ID { get; set; }
    }
    public class GetMandateIDProperties
    {
        public string MandateId { get; set; }
    }
}
