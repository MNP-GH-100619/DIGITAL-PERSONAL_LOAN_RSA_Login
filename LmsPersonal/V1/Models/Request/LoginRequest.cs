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
   
    public class LoginRequest
    {
        #region Declaration

        [JsonProperty("EncryptedText")]
        public string ENCRYPTED_TEXT { get; set; }

        [JsonProperty("EncryptedTextPwd")]
        public string ENCRYPTED_TEXT_PWD { get; set; }
        #endregion



    }

}
