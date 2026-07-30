using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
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
    //public class settlementProperties
    //{
    //    public string collection_date { get; set; }
    //    public byte[] attachment { get; set; }
    //    public string user_id { get; set; }
    //    public string Message { get; set; }

    //}
}
