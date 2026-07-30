using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class OverSightProperties
    {
        
       
    }
    public class GetDashboardDetailsProperties
    {
        [JsonProperty("LOANID")]
        public string loan_id { get; set; }
        [JsonProperty("APPLICATIONID")]
        public string application_id { get; set; }
        [JsonProperty("CUSTOMERNAME")]
        public string customer_name { get; set; }
        [JsonProperty("LOANDATE")]
        public DateTime loan_date { get; set; }
        [JsonProperty("BRANCH")]
        public string branch_name { get; set; }
        [JsonProperty("LOANAMOUNT")]
        public decimal loan_amount { get; set; }
        [JsonProperty("VERIFYSTATUS")]
        public string verifystatus { get; set; }

    }
    public class GetDashboardDetailsByLoanNoProperties
    {
        [JsonProperty("LOANID")]
        public string loan_id { get; set; }
        [JsonProperty("APPLICATIONID")]
        public string application_id { get; set; }
        [JsonProperty("CUSTOMERNAME")]
        public string customer_name { get; set; }
        [JsonProperty("LOANDATE")]
        public DateTime loan_date { get; set; }
        [JsonProperty("BRANCH")]
        public string branch_name { get; set; }
        [JsonProperty("LOANAMOUNT")]
        public decimal loan_amount { get; set; }
        [JsonProperty("PRODUCT")]
        public string product { get; set; }
        [JsonProperty("SCHEME")]
        public string scheme { get; set; }
        [JsonProperty("VERIFYSTATUS")]
        public string verifystatus { get; set; }
        [JsonProperty("CUSTOMERID")]
        public string customerid { get; set; }

    }
    public class GetDocumentDetailsByLoanNoProperties
    {
        [JsonProperty("CUSTNAME")]
        public string custname { get; set; }
        [JsonProperty("APPLICANTTYPE")]
        public string applicanttype { get; set; }
        //[JsonProperty("PAN")]
        //public byte[] pan { get; set; }
        //[JsonProperty("AADHARFRONT")]
        //public byte[] AADHARFRONT { get; set; }
        //[JsonProperty("AADHARBACK")]
        //public byte[] AADHARBACK { get; set; }
        [JsonProperty("PAN")]
        public string pan { get; set; }
        [JsonProperty("AADHARFRONT")]
        public string AADHARFRONT { get; set; }
        [JsonProperty("AADHARBACK")]
        public string AADHARBACK { get; set; }
        [JsonProperty("CUSTPHOTO")]
        public byte[] CUSTPHOTO { get; set; }
    }
    public class GetDocumentDetailsHistoryProperties
    {
        [JsonProperty("CUSTNAME")]
        public string custname { get; set; }
        [JsonProperty("APPLICANTTYPE")]
        public string applicanttype { get; set; }
        [JsonProperty("PAN")]
        public string pan { get; set; }
        [JsonProperty("AADHARFRONT")]
        public string AADHARFRONT { get; set; }
        [JsonProperty("AADHARBACK")]
        public string AADHARBACK { get; set; }
        //[JsonProperty("PAN")]
        //public byte[] pan { get; set; }
        //[JsonProperty("AADHARFRONT")]
        //public byte[] AADHARFRONT { get; set; }
        //[JsonProperty("AADHARBACK")]
        //public byte[] AADHARBACK { get; set; }
        [JsonProperty("CUSTPHOTO")]
        public byte[] CUSTPHOTO { get; set; }
        [JsonProperty("slno")]
        public int slno { get; set; }
    }

}
