using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class Customer_Phone_Request
    {
        [JsonPropertyName("loan_id")]

        public string loan_id { get; set; }
    }
}
