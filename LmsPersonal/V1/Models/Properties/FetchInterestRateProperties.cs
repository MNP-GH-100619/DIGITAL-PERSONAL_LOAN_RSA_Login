using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class FetchInterestRateProperties
    {
        public int Amount { get; set; }
        public int INTEREST_RATE { get; set; }
        public int TENURE { get; set; }
        

    }

    public class MobileDataProperties
    {
        public int phone1 { get; set; }

        public int phone2 { get; set; }
    }
}
