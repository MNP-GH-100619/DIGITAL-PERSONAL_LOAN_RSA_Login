using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class ProductMasterProperties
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
    public class CommonMasterProperties1
    {
        [JsonProperty("CommonDataID")]
        public int COMMON_DATA_ID { get; set; }
        [JsonProperty("CommonDataName")]
        public string COMMON_DATA_NAME { get; set; }
        [JsonProperty("Description")]
        public string DESCRIPTION { get; set; }
    }
}
