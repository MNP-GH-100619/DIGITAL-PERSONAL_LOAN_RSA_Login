using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class SoaRequest
    {
        public string loan_id { get; set; }
    }
    public class BounceChargeRequest
    {
        public string loan_id { get; set; }
    }
    public class GetChargeDtlRequest
    {
        public string LOAN_ID { get; set; }
    }
}
