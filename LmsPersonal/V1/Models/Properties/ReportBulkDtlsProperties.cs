using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class ReportBulkDtlsProperties
    {
        public string loanid { get; set; }
        public string loan_date { get; set; }
        public int eligibility_amount { get; set; }
        public string payment_mode { get; set; }
        public string remarks { get; set; }


    }
}
