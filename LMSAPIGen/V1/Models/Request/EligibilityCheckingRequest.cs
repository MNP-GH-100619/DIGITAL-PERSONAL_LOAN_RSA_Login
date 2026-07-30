using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class EligibilityCheckingRequest
    {
        public string CustId { get; set; }
        public string customerName { get; set; }
        public long maxAmount { get; set; }
        public long maxTennure { get; set; }
        public long maxROI { get; set; }
    }
}
