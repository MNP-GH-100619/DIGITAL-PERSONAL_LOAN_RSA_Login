using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class ReportBulkDtlsRequest
    {
        public int firmid { get; set; }
        public string fromdt { get; set; }
        public string todt { get; set; }
    }
}
