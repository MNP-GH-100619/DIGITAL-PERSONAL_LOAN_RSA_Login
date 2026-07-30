using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class SchemaProperties
    {
        public int schema_id { get; set; }
        public string SCHEME_NAME { get; set; }
        public string PRODUCT_NAME { get; set; }
        public int PRODUCT_ID { get; set; }
        public string value_type { get; set; }
        public int VALUE1 { get; set; }
        public int VALUE2 { get; set; }
        public int LOAN_AMOUNT_FROM { get; set; }
        public int LOAN_AMOUNT_TO { get; set; }
        public int CIBIL_SCORE_RANGE { get; set; }
        public int INTREST_RATE { get; set; }
        public int PROCESSING_FEE { get; set; }
        public int TENURE_FROM { get; set; }
        public int TENURE_TO { get; set; }
        public string VALIDITY_FROM { get; set; }
        public string VALIDITY_TO { get; set; }
        public int STATUS { get; set; }
        public string REQUESTER { get; set; }
        public string REQUEST_DATE { get; set; }
        public string APPROVER { get; set; }
        public string APPROVE_DATE { get; set; }
        public string REMARKS { get; set; }
    }
}
