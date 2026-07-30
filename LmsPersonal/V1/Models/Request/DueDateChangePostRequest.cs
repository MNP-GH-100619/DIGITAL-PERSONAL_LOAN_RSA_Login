using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class DueDateChangePostRequest
    {
        public string loan_id { get; set; }
        public int product_id { get; set; }
        public int firm_id { get; set; }
        public int branch_id { get; set; }
        public string input_data { get; set; }
        public string User_id { get; set; }
        public string attachement { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public int flag { get; set; }


    }
}
