using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class EnachUrlRequest
    {
        [JsonProperty("ReferenceId")]
        //[Required(ErrorMessage = "ReferenceId is required")]
        public string ReferenceId { get; set; }
    }
}
