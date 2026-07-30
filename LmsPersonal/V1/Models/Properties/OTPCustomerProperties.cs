using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class OTPCustomerProperties
    {
        public long firm_id { get; set; }
        public long branch_id { get; set; }
        public string cust_id { get; set; }
        public string cust_name { get; set; }
        public string phone1 { get; set; }
        public string phone2 { get; set; }
        public string fat_hus { get; set; }
        public string house_name { get; set; }
        public string locality { get; set; }
        public long pin_serial { get; set; }
        public long country_id { get; set; }
        public string last_modi_date { get; set; }
        public string street { get; set; }
        public string name { get; set; }
        public long name_pre { get; set; }
        public string share_no { get; set; }
        public string card_no { get; set; }
        public string alt_house_name { get; set; }
        public string alt_locality { get; set; }
        public long alt_pin_serial { get; set; }
        public long sharecount { get; set; }
        public long isactive { get; set; }
        public long created_by { get; set; }
        public string created_date { get; set; }
        public long modified_by { get; set; }
        public string modified_date { get; set; }
        public long pref_lang { get; set; }

    }
}
