using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class NewPlLoginRequest
    {
        public string emp_code { get; set; }

    }
   public class GetloginDataRequest
    {
        public int EMP_CODE { get; set; }
        public int branchID { get; set; }
    }
}
