using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;

namespace LMSAPIGen.V1.Models.Request
{
    public class LoanSearchRequest
    {
       // [Required(ErrorMessage = "Search value is required")]
        [JsonProperty("SearchValue")]
        public int SEARCH_VALUE { get; set; }
       // [Required(ErrorMessage = "Search type is required")]
        [JsonProperty("SearchType")]
        public string SEARCH_TYPE { get; set; }
       // [Required(ErrorMessage = "Search data is required")]
        [JsonProperty("SearchData")]
        public string SEARCH_DATA { get; set; }

        [JsonProperty("flag")]
        public int flag { get; set; }
        
    }

    public class getPaymentModesRequest
    {
      
        [JsonProperty("flag")]
        public int flag { get; set; }

        [JsonProperty("product_id")]
        public int product_id { get; set; }
    }
}
