using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace LMSAPIGen.V1.Models.Request
{
    public class SaarthiAPIRequest
    {
    }

    public class SaarthiApiRequest
    {
        public string client_id { get; set; }
        public string client_secret { get; set; }

    }

    public class RefreshTokenRequest
    {
        public string refresh_token { get; set; }
    }

    public class GetStatusRequest
    {

        public IList<string> requestId { get; set; }


    }

    public class PushtoSystemRequest
    {
        public List<PushtoSystemDataRequest> data { get; set; }
    }
    public class PushtoSystemDataRequest
    {
        public string loan_id { get; set; }
        public string phone_number { get; set; }
        public string first_name { get; set; }
        public DateTime due_date { get; set; }
        public string amount { get; set; }
        public Enum flow_type { get; set; }
        public Enum language { get; set; }
        public string email_id { get; set; }
        public string second_name { get; set; }
        public string mother_tongue { get; set; }
        public Enum gender { get; set; }
        public DateTime date_of_birth { get; set; }
        public string age { get; set; }
        public string qualification { get; set; }
        public string profession { get; set; }
        public DateTime salary_date { get; set; }
        public string country_code { get; set; }
        public string alternate_number { get; set; }
        public string alternate_number1 { get; set; }
        public string alternate_number2 { get; set; }
        public string relative_contact_number { get; set; }
        public string secondary_email_id { get; set; }
        public string permanent_address { get; set; }
        public string residential_address { get; set; }
        public string office_address { get; set; }
        public string relative_address { get; set; }
        public string state { get; set; }
        public string district { get; set; }
        public string taluka { get; set; }
        public string pincode { get; set; }
        public int preferred_calling_time_start { get; set; }
        public int preferred_calling_time_end { get; set; }
        public string preferred_payment_method { get; set; }
        public int preferred_payment_date_start { get; set; }
        public int preferred_payment_date_end { get; set; }
        public string preferred_comm_method { get; set; }
        public Boolean is_dnd_active { get; set; }
        public int total_loans_taken { get; set; }
        public string loan_category { get; set; }
        public string acct_number { get; set; }
        public string bank_name { get; set; }
        public string branch_address { get; set; }
        public string cohort { get; set; }
        public string approved_loan_amt { get; set; }
        public int interest_rate { get; set; }
        public DateTime loan_date { get; set; }
        public DateTime loan_approval_date { get; set; }
        public DateTime loan_disbursal_date { get; set; }
        public int total_emis_paid { get; set; }
        public string emi_payment_frequency { get; set; }
        public DateTime loan_end_date { get; set; }
        public string loan_tenure { get; set; }
        public string collateral_type { get; set; }
        public int collateral_value { get; set; }
        public string asset_class { get; set; }
        public string credit_score { get; set; }
        public decimal avg_tt { get; set; }
        public decimal avg_ring_time { get; set; }
        public Boolean partial_payment_tendency { get; set; }
        public int min_conn_attempt { get; set; }
        public int pay_duration_after_first_reminder { get; set; }
        public DateTime last_called_on { get; set; }
        public DateTime last_connected_on { get; set; }
        public string call_disposition { get; set; }
        public string delay_reason { get; set; }
        public int total_late_payments { get; set; }
        public string hang_up_tendency { get; set; }
        public DateTime follow_up_date { get; set; }
        public DateTime call_back_date_time { get; set; }
        public DateTime ptp_date { get; set; }
        public string lead_id { get; set; }
        public string lead_call_id { get; set; }
        public string call_type { get; set; }
        public string nach { get; set; }
        public string region { get; set; }
        public int current_ptp_days { get; set; }
        public int no_of_loans { get; set; }
        public string vertical { get; set; }
        public string organization_contactperson { get; set; }
        public string type_of_borrower { get; set; }
        public string bucket { get; set; }

    }
    public class PushPaymentDetailsRequest
    {
        public List<PushPaymentDetailsDataRequest> data { get; set; }
    }
    public class PushPaymentDetailsDataRequest
    {
        public string loan_id { get; set; }
        public int phone_number { get; set; }
        public int amount_paid { get; set; }
        public Boolean emi_complete_payment_done { get; set; }
    }
}
