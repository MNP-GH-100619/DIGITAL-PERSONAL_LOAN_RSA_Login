using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class GetPayuDetailsProperties
    {
        public int loan_id { get; set; }
        public DateTime tra_dt { get; set; }
        public string amount { get; set; }

        public int status { get; set; }
        public int order_id { get; set; }
        public string PAYU_TRA_ID { get; set; }
    }
    public class GetpaymentModesProperties
    {
        public string payment_mode { get; set; }
        public string descr { get; set; }
        public string amount_above { get; set; }
        public string amount_below { get; set; }
        public string amount_range { get; set; }

    }
}
