using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.CustomerValidationMessages;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Request
{
    public class ProductMasterRequest
    {
    }
    public class FirmRequest1
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public string FIRM_ID { get; set; }

        [JsonProperty("ProductID")]
        public string ProductID { get; set; }
    }
    public class CommonMasterRequest1
    {
        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.firmID)]
        //[Range(Constants.Ints.rangeValidatorFrom_0, int.MaxValue, ErrorMessage = Invalid.firmID)]

        [JsonProperty("FirmID")]
        public int FIRM_ID { get; set; }

        //[Required(ErrorMessage = GlobalValues.CustomerValidationMessages.Required.CommonDataType)]
        //[Range(Constants.Ints.rangeValidatorFrom_1, int.MaxValue, ErrorMessage = Invalid.CommonDataType)]

        [JsonProperty("CommonDataTypeID")]
        public int COMMON_DATA_TYPE_ID { get; set; }



    }
}
