using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class EsignDocSaveProperties
    {
        public string loan_id { get; set; }
        public string document_id { get; set; }
        public DateTime agreement_date { get; set; }
        public string ip_address { get; set; }
        public string agreement_type { get; set; }
    }
}
