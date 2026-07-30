using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class DueDateChangeGetApprovalRequest
    {
        public string loan_id { get; set; }
        public int product_id { get; set; }
        public int firm_id { get; set; }
        public int branch_id { get; set; }
        public string User_id { get; set; }
    }
}
