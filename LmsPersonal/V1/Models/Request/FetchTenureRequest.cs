using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class FetchTenureRequest
    {
        public string CUSTOMER_ID { get; set; }
        public string LOAN_AMOUNT { get; set; }
    }
}
