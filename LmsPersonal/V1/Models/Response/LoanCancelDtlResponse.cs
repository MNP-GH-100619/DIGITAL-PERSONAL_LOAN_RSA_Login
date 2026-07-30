using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;

namespace LmsPersonal.V1.Models.Response
{
    public class LoanCancelDtlResponse :BaseResponse
    {
        public List<LoanCancelPoperties> LoanDetails;
    }
}
