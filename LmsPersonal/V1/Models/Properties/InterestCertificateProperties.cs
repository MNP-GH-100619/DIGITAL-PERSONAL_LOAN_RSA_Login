using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class InterestCertificateProperties
    {
        public decimal principal { get; set; }
        public decimal interest { get; set; }
        public string interestOnlyInstallment { get; set; }
        public decimal propertyValue { get; set; }
        public string fromyr { get; set; }
        public string toyr { get; set; }
        public int typeflag { get; set; }
        public string principalAmt { get; set; }
        public string interestAmt { get; set; }
        public string valueAmt { get; set; }
        public string productName { get; set; }

        public string coapplicant { get; set; }

    }
}
