using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Properties
{
    public class LoginProperties1
    {
    }
    public class ProductMasterProperties1
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("ProductID")]
        public int PRODUCT_ID { get; set; }
        [JsonProperty("ProductCode")]
        public string PRODUCT_CODE { get; set; }
        [JsonProperty("ProductName")]
        public string PRODUCT_NAME { get; set; }
        [JsonProperty("ProductDesc")]
        public string PRODUCT_DESC { get; set; }
        [JsonProperty("ProductTypeID")]
        public int PRODUCT_TYPE_ID { get; set; }
        [JsonProperty("LoanSanctionTypeID")]
        public int LOAN_SANCTION_TYPE_ID { get; set; }
        [JsonProperty("SecurityTypeID")]
        public int SECURITY_TYPE_ID { get; set; }
        [JsonProperty("StatusID")]
        public int STATUS_ID { get; set; }
        [JsonProperty("IsActive")]
        public string IS_ACTIVE { get; set; }
        [JsonProperty("ProductType")]
        public string PRODUCT_TYPE { get; set; }
        [JsonProperty("LoanSanctionType")]
        public string LOAN_SANCTION_TYPE { get; set; }
        [JsonProperty("SecurityType")]
        public string SECURITY_TYPE { get; set; }
        [JsonProperty("ProductAccNo")]
        public int PRODUCT_ACCNO { get; set; }
    }
    public class FirmMasterProperties1
    {
        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("FirmName")]
        public string FIRM_NAME { get; set; }

    }
    public class ReportDetails1Properties
    {
        [JsonProperty("REPORTID")]
        public int REPORT_ID { get; set; }
        [JsonProperty("REPORTNAME")]
        public string REPORT_NAME { get; set; }
        [JsonProperty("REPORTPARM1")]
        public string REPORT_PARM1 { get; set; }
        [JsonProperty("REPORTPARM2")]
        public string REPORT_PARM2 { get; set; }
        [JsonProperty("REPORTPARM22")]
        public string REPORT_PARM22 { get; set; }
        [JsonProperty("REPORTPARM3")]
        public string REPORT_PARM3 { get; set; }
        [JsonProperty("REPORTPARM41")]
        public string REPORT_PARM41 { get; set; }
        [JsonProperty("REPORTPARM42")]
        public string REPORT_PARM42 { get; set; }
        [JsonProperty("REPORTPARM5")]
        public string REPORT_PARM5 { get; set; }
        [JsonProperty("STATUS")]
        public int STATUS { get; set; }
        [JsonProperty("UPDATEDDATE")]
        public string UPDATED_DATE { get; set; }
    }
   
}
