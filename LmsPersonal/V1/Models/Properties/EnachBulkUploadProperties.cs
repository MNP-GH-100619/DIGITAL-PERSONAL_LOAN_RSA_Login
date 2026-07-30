using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class EnachBulkUploadProperties
    {
        public int excel_id { get; set; }
        public string mandate_id { get; set; }
        public string customer_name { get; set; }
        public string loan_id { get; set; }
        public decimal installment_amount { get; set; }
        public string transaction_type { get; set; }
        public decimal interest_amount { get; set; }
        public decimal late_fee { get; set; }
        public string due_date { get; set; }
        public int firm_id { get; set; }
        public int branch_id { get; set; }
        public string enter_by { get; set; }
        public string enter_date { get; set; }
       
    }
    public class EnachBulkReportProperties
    {
        public string loan_id { get; set; }
        public string resubmission_category { get; set; }
        public string due_date { get; set; }
        public string customer_ID { get; set; }
        public string resubmission_date { get; set; }
        public string first_submission_date { get; set; }
    }
    public class EnachDuplicationlist
    {
        public DateTime first_submissiondate { get; set; }
        public string mandate_id { get; set; }
        public int statusid { get; set; }


    }
}
