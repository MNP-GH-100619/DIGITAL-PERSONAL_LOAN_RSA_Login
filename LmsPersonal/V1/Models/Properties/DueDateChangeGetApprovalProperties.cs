using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class DueDateChangeGetApprovalProperties
    {
        public string loan_id { get; set; }
        public int product_id { get; set; }
        public int branch_id { get; set; }
        public string customer_id { get; set; }
        public string customer_name { get; set; }
        public string loan_date { get; set; }
        public int loan_amount { get; set; }
        public int installment_paid { get; set; }
        public string current_due { get; set; }
        public string due_date { get; set; }
        public string due_day { get; set; }
        public int gap_days_interest { get; set; }
        public string next_due_date { get; set; }
        public string gap_days_interest_ampunt { get; set; }
        public string additional_charges { get; set; }
        public string transaction_date { get; set; }
        public string rescheduling_effective_date { get; set; }
        public string GAP_DAYS_INTEREST_TREATMENT { get; set; }
        public string treatment_details { get; set; }
        public int installment_amount { get; set; }
        public byte[] ATTACHEMENT { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public string attachementName { get; set; }
        public string reason { get; set; }
        public string comments { get; set; }
        public string REQUESTED_BY { get; set; }
        public string REQUESTED_NAME { get; set; }
        public string REQUESTED_ON { get; set; }
        public string due_date_change_id { get; set; }
        public string due_date_change_cancel_id { get; set; }
        public int document_id { get; set; }
    }
}
