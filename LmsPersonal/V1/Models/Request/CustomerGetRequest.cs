using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
   
    public class CustomerGetRequest
    {
        #region Declaration
      

        [Required(ErrorMessage = "Login ID is required")]
        [StringLength(15, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoginID")]
        public string LOGIN_ID { get; set; }

        [JsonProperty("token")]
        public string token { get; set; }

        #endregion

    }



    public class getCollectionTypeRequest
    {
        [JsonProperty("toMonth")]
        public int toMonth { get; set; }
        [JsonProperty("rowCount")]
        public int rowCount { get; set; }
    }
    public class TypeRequest
    {
        public int typeID { get; set; }
    }
}
