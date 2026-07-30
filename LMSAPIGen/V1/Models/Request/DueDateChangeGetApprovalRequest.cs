using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class DueDateChangeGetApprovalRequest
    {
        public string loan_id { get; set; }
        public string product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string User_id { get; set; }
    }
}
