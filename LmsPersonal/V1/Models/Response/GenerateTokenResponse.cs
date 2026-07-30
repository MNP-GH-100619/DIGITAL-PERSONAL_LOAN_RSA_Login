using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class GenerateTokenResponse:BaseResponse
    {
        public string Token { get; set; }
        public string Message { get; set; }
    }
}
