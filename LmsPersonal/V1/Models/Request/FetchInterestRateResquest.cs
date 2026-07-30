using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class FetchInterestRateResquest
    {
        public string CUSTOMER_ID { get; set; }
        public int LOAN_AMOUNT { get; set; }
        public int TENURE { get; set; }
        public int type_id { get; set; }
    }
}
