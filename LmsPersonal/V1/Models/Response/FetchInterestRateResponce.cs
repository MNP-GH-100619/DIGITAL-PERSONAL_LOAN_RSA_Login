using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class FetchInterestRateResponce : BaseResponse
    {
       // public int INTEREST_RATE { get; set; }
        public List<FetchInterestRateProperties> list;
    }
}
