using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class CollectionDProperties
    {
        [JsonProperty("firmID")]
        public int FIRM_ID { get; set; }
        [JsonProperty("branchID")]
        public int BRANCH_ID { get; set; }
        [JsonProperty("CollectionAmount")]
        public decimal COLLECTION_AMOUNT { get; set; }
        [JsonProperty("ReceiptDate")]
        public DateTime RECEIPT_DATE { get; set; }
        [JsonProperty("transID")]
        public int TRANS_ID { get; set; }
        [JsonProperty("ReceptNo")]
        public string RECEIPT_NUMBER { get; set; }

        [JsonProperty("instrument_reference_no")]
        public string instrument_reference_no { get; set; }

        [JsonProperty("payment_mode")]
        public string payment_mode { get; set; }

        [JsonProperty("account_type")]
        public string account_type { get; set; }
    }
    public class dataProperties
    {
        public string LOAN_ID { get; set; }
        public string TRANS_ID { get; set; }

        public byte[] ATTACHMENT { get; set; }
        public string USERID { get; set; }
        public string ATTACHEMENTNAME { get; set; }
        public string ATTACHEMENT_EXT { get; set; }
       public int amount { get; set; }
        public string REQUESTED_NAME { get; set; }
    }
}
