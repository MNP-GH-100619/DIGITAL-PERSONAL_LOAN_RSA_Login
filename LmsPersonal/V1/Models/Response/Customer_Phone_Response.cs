using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class Customer_Phone_Response : BaseResponse
    {
        [JsonPropertyName("cust_id")]
        public string Cust_id { get; set; }
    }
}
