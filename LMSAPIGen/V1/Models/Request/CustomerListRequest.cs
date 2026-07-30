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
   
    public class CustomerListRequest
    {
        #region Declaration

        //[Required(ErrorMessage = "Branch ID is required")]
        //[Range(Constants.Ints.rangeValidatorFrom_1,int.MaxValue, ErrorMessage = "Please use valid branch id")]
        [JsonProperty("BranchID")]
        public int BRANCH_ID { get; set; }

        #endregion

    }

}
