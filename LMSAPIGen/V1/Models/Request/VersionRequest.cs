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
   
    public class VersionRequest
    {
        #region Declaration
       
        [JsonProperty("VersionID")]
       // [Required(ErrorMessage = "Version ID is required")]
        public string VERSION_ID { get; set; }
        #endregion

    }

}
