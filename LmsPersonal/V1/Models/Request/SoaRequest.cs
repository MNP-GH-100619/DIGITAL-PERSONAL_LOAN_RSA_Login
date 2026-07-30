using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class SoaRequest
    {
        public int loan_id { get; set; }
    }
    public class BounceChargeRequest
    {
     public string loan_id { get; set; }
    }
    public class GetChargeDtlRequest
    {
        public int LOAN_ID { get; set; }
    }
}
