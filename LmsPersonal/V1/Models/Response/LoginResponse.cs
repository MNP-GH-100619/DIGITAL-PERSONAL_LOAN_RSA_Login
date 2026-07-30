using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LMSAPI.V1.Models.Properties;
using LmsPersonal.V1.Models.Properties;
using static GlobalValues.GlobalVariables;

namespace LMSAPI.V1.Models.Response
{
    public class LoginResponse : BaseResponse
    {
        public string EncryptedText;
        public string EncryptedTextPwd;



        
    }
}
