using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class OTPIdentityProperties
    {
        public long identity_id { get; set; }
        public string id_number { get; set; }
        public string issue_dt { get; set; }
        public string exp_dt { get; set; }
        public string issue_plce { get; set; }
        public string descr { get; set; }
        public string cust_id { get; set; }
        public long exservice_status { get; set; }
        public string pension_order { get; set; }
        public long address_proof { get; set; }
        public long modi_user { get; set; }
        public long kycof { get; set; }
    }
}
