using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class ForeclosurePropoerties
    {
        [JsonProperty("FuturePrincipleDue")]
        public decimal future_principle_due { get; set; }
        [JsonProperty("PrincipleDueEmi")]
        public decimal principle_due_on_emi { get; set; }

        [JsonProperty("InterestDuePeriod")]
        public decimal intrest_due_gap_period { get; set; }
        [JsonProperty("ChargePaid")]
        public decimal charges_paid { get; set; }
        [JsonProperty("ChargeDue")]
        public decimal charge_due { get; set; }
        [JsonProperty("ForcloserCharge")]
        public decimal forcloser_charges { get; set; }
        [JsonProperty("UnrealizedReceipt")]
        public decimal unrealized_receipts { get; set; }



        [JsonProperty("LatePaymentFeeCharge")]
        public decimal latePaymentFeeCharge { get; set; }
        [JsonProperty("LatepaymentInterestCharge")]
        public decimal latepaymentinterestcharge { get; set; }
        [JsonProperty("ChequeCharge")]
        public decimal chequecharge { get; set; }
        [JsonProperty("OtherCharge")]
        public decimal othercharge { get; set; }
        [JsonProperty("PendingInstallment")]
        public decimal pendinginstallment { get; set; }
        [JsonProperty("Refund")]
        public decimal refund { get; set; }
        [JsonProperty("WavierAmt")]
        public decimal wavieramt { get; set; }
        [JsonProperty("TotalReceivable")]
        public decimal totalreceivable { get; set; }

        [JsonProperty("PerdayIntrst")]
        public decimal perdayintrst { get; set; }
        [JsonProperty("InterestChargeTill")]
        public decimal IntrstTill { get; set; }

        [JsonProperty("TotalOutstanding")]
        public decimal TotalOutstanding { get; set; }
        [JsonProperty("ForeClosureChargePercentage")]
        public string Foreclosurechargepercentage { get; set; }

    }
}
