using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LmsPersonal.V1.Models.Properties
{
    public class AdhocProperties
    {
    }
    public class AdhocChargeProperties
    {
        [JsonProperty("ChargeId")]
        public int CHARGE_ID { get; set; }
        [JsonProperty("ChargeCode")]
        public string CHARGE_CODE { get; set; }
        [JsonProperty("ChargeDesc")]
        public string CHARGE_DESCRIPTION { get; set; }
    }
}
