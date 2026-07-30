using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class SoaProperties
    {
        public string npa_category { get; set; }
        public string accounting_classification { get; set; }
        public string npa_date { get; set; }
        public string npa_release_date { get; set; }
    }
    public class BounceChargeProperties
    {
        public string charge { get; set; }
    }
    public class GetChargeDtlProperties
    {
        public decimal Foreclosure_charge { get; set; }
        public decimal Loan_balance { get; set; }
        public decimal Bounce_charge { get; set; }

    }
}
