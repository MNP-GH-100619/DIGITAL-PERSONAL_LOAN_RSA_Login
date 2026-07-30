using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class OTPNeftCustomerProperties
    {
        public long branch_id { get; set; }
        public long firm_id { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public string ifsc_code { get; set; }
        public string beneficiary_branch { get; set; }
        public string beneficiary_account { get; set; }
        public long acc_type { get; set; }
        public byte[] id_proof { get; set; }
        public string verify_status { get; set; }
        public string user_id { get; set; }
        public string reject_reason { get; set; }
        public long mobile_number { get; set; }
        public string reason_phone { get; set; }
        public string tra_dt { get; set; }
        public long bank_id { get; set; }
        public string modify_dt { get; set; }
        public long moduleid { get; set; }
        public long status { get; set; }
        public string cust_ref_id { get; set; }
        public string verified_by { get; set; }
        public string verified_dt { get; set; }
        public long serialno { get; set; }
        public string remark { get; set; }
    }
}
