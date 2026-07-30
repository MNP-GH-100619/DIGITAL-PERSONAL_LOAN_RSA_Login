using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class InstallmentDtlProperties
    {
        [JsonProperty("mxinst")]
        public decimal mx_inst { get; set; }

        [JsonProperty("mxTenure")]
        public decimal mx_Tenure { get; set; }

        [JsonProperty("balance")]
        public decimal Balance { get; set; }

    }
    public class settlementProperties
    {
        // public string loan_id { get; set; }
        public string collection_date { get; set; }
        public byte[] attachment { get; set; }

        public string userid { get; set; }
        public string attachementName { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public float amount { get; set; }
        public string emp_name { get; set; }
    }
        public class SettlementtDtlProperties
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public string value_date { get; set; }
        public string loan_date { get; set; }
        public decimal loan_amount { get; set; }
        public decimal installment_paid { get; set; }
        public decimal total_installment { get; set; }
        public decimal unpaid_installment { get; set; }
        public decimal principal_outstanding { get; set; }
        public decimal interest_on_above { get; set; }
        public decimal balance_on_account { get; set; }
        public decimal overdue_interest { get; set; }
        public decimal other_charges { get; set; }
        public decimal settlement_amount { get; set; }
        public decimal final_amount { get; set; }
        public decimal waiver_amount { get; set; }
        public string remarks { get; set; }
        public string reason_id { get; set; }
        public string enter_by { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_ON { get; set; }
        public string Legally { get; set; }
        [JsonProperty("SettlementFlag")]
        public string SettlementFlag { get; set; }
        [JsonProperty("AdditionalCharge")]
        public decimal AdditionalCharge { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        public string REQUESTED_NAME { get; set; }
        [JsonProperty("SALES_PRICE")]
        public string SALES_PRICE { get; set; }
        //public string attachement_ext { get; set; }
        public string linkedloanid { get; set; }
        public int document_id { get; set; }
        public int FORE_CLOSURE_PERCENT { get; set; }
    }
    public class WaiverBifuricationProperties
    {
        [JsonProperty("ChargeId")]
        public string ChargeId { get; set; }
        [JsonProperty("ChargeName")]
        public string ChargeName { get; set; }
        [JsonProperty("ChargeAmount")]
        public decimal ChargeAmount { get; set; }
        [JsonProperty("ClosureChargeAmount")]
        public string ClosureChargeAmount { get; set; }
    }
    public class loansettleadditionalchargeProperties
    {
        [JsonProperty("ChargeId")]
        public string ChargeId { get; set; }
        [JsonProperty("ChargeName")]
        public string ChargeName { get; set; }
        [JsonProperty("ChargeRate")]
        public string ChargeRate { get; set; }
        [JsonProperty("ComputedOn")]
        public string ComputedOn { get; set; }
        [JsonProperty("Amount")]
        public string Amount { get; set; }
        [JsonProperty("TotalChargedAmount")]
        public string TotalChargedAmount { get; set; }
        [JsonProperty("TaxAmount")]
        public string TaxAmount { get; set; }
        [JsonProperty("TaxableAmount")]
        public string TaxableAmount { get; set; }
        [JsonProperty("LoanState")]
        public string LoanState { get; set; }
        [JsonProperty("CustState")]
        public string CustState { get; set; }
        [JsonProperty("gstrate")]
        public string gstrate { get; set; }
        [JsonProperty("gststatus")]
        public string gststatus { get; set; }
        [JsonProperty("cessrate")]
        public string cessrate { get; set; }
        [JsonProperty("cessstatus")]
        public string cessstatus { get; set; }


    }
}

