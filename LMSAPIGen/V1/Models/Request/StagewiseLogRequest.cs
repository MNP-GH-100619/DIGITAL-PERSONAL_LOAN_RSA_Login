using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class StagewiseLogRequest
    {
          [JsonProperty("CustomerID")]
          //  [Required(ErrorMessage = "Customer id is required")]
            public string CUSTOMER_ID { get; set; }

            [JsonProperty("Stage")]
           // [Required(ErrorMessage = "Stage is required")]
            public string STAGE { get; set; }

          

    }    
}
