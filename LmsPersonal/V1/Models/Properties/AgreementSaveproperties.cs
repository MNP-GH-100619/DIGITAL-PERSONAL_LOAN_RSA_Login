using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class AgreementSaveproperties
    {
    }

    public class getlanguageDetails
    {
        public int language_id { get; set; }
        public string language_name { get; set; }
        public string mobile_no { get; set; }
    }

    public class getLoanIdDetailsProp
    {
        public int loan_id { get; set; }
        public double interest_rate { get; set; }
        public string loan_amount { get; set; }

        public int tenure { get; set; }
        public string customer_name { get; set; }
        public string customer_id { get; set; }
        public int firm_id { get; set; }
        public DateTime loan_date { get; set; }
        public int scheme_id { get; set; }
        public string ip_address { get; set; }
        public string mob { get; set; }
        public string docId { get; set; }
    }
   
}
