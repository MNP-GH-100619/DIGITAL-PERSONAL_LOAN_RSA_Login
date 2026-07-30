using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class CustomerRemovalRequest
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.AccountNo)]

        [JsonProperty("CustomerID")]
        public string CustomerID { get; set; }
    }
}
