using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class GSTCalculationRequest
    {
        public long CustId { get; set; }

        public string paymode { get; set; }
        public long Amount { get; set; }
       
    }
}
