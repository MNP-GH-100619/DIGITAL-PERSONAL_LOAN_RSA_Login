using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;

namespace LmsPersonal.V1.Models.Response
{
    public class MobileAgreementResponse : BaseResponse
    {
        public string loan_id { get; set; }
        public string loan_date { get; set; }
    }
}
