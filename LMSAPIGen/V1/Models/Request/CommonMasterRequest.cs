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
    public class CommonMasterRequest
    {     

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.CommonDataType)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.CommonDataType)]
    
        [JsonProperty("CommonDataTypeID")]
        public int COMMON_DATA_TYPE_ID { get; set; }

        

    }
}
