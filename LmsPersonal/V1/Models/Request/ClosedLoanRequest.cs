using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class ClosedLoanRequest
    {
        public string Start_Date { get; set; }
        public string End_Date { get; set; }
    }
    public class GetloanidRequest
    {
        public string Cust_id { get; set; }
    }
}
