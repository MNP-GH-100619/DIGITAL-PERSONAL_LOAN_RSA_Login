using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class OTPCustomerTemplateProperties
    {
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        //public string birth_date { get; set; }
        //public string gender { get; set; }
        //public string mobile { get; set; }
        //public string alt_phone { get; set; }
        //public string curr_addr { get; set; }
        //public long pin_code { get; set; }
        //public string perm_addr { get; set; }
        //public long perm_pin { get; set; }
        //public string alt_addr { get; set; }
        //public long alt_pin { get; set; }
        //public string occupation { get; set; }
        //public string profile { get; set; }
        //public long income { get; set; }
        //public string pan { get; set; }
        //public string kyc_typ { get; set; }
        //public string kyc_number { get; set; }
        //public string marital_status { get; set; }
        //public string resident_status { get; set; }
        //public string citizenship_stat { get; set; }
        //public string religion { get; set; }
        //public string caste { get; set; }
        //public string father_name { get; set; }
        //public string mother_name { get; set; }
        //public string ifsc { get; set; }
        //public string bank_account { get; set; }
        //public string acc_holder { get; set; }
        //public string acc_type { get; set; }
        //public string loan_num { get; set; }
        //public decimal loan_amt { get; set; }
        //public string laon_dt { get; set; }
        //public long emi { get; set; }
        //public long tenure { get; set; }
        //public long emi_compltd { get; set; }
        //public long bounces_12_mnt { get; set; }
        //public long bounces_24_mnt { get; set; }
        //public long bounces_36_mnt { get; set; }
        //public long pending_emi { get; set; }
        //public long loan_otstanding { get; set; }
        //public string type_of_loan { get; set; }
        //public long int_rate_pa { get; set; }
        public long pl_eligibility { get; set; }
        //public long status_id { get; set; }
        public long slno { get; set; }
        //public string remarks { get; set; }
        //public long cust_dup_cnt { get; set; }
        public long kyc_stat { get; set; }
        public long photo_stat { get; set; }
        public decimal pl_roi { get; set; }
        public long pl_tenure { get; set; }
        public long neft_stat { get; set; }
    }
}
