using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class ApplicationidRequest
    {
        public string customer_id { get; set; }
        public string RATE_OF_INTEREST { get; set; }
        public string TENURE { get; set; }
        public string LOAN_AMOUNT { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string INSURANCE_AMOUNT { get; set; }
        public string SCHEME_ID { get; set; }
        public string EMI_AMOUNT { get; set; }
        public string GST { get; set; }
        public string TOTAL_INTEREST { get; set; }
        public string TOTAL_PAYABLE { get; set; }
        public string PROCESSING_FEE { get; set; }
        public string NET_RECEIVABLE { get; set; }
        public string REMARKS { get; set; }
        public string Transfered_LoanAmt { get; set; }

    }

    public class CustomerDtlRequest
    {

        public string APPLICATION_ID { get; set; }
        public string NAME { get; set; }
        public string FATHER_NAME { get; set; }
        public string MOTHER_NAME { get; set; }
        public string DOB { get; set; }
        public string GENDER { get; set; }
        public string ADDRESS { get; set; }
        public string PINCODE { get; set; }
        public string LANDMARK { get; set; }
        public string HOME_DISTANCE { get; set; }
        public string JOB_TITLE { get; set; }
        public string OFFICE_ADDRESS { get; set; }
        public string OFFICE_CONTACT_NUMBER { get; set; }
        public string OFFICE_PINCODE { get; set; }
        public string MONTHLY_INCOME { get; set; }
        public string MONTHLY_FAMILY_INCOME { get; set; }
        public string HOME_CATEGORY { get; set; }
        public string EMAIL { get; set; }
        public string EMPLOYMENT_CATEGORY { get; set; }
        public string employment_Sector { get; set; }
        public string office_name { get; set; }
        public string add_contact_no { get; set; }
        public string cut_whatsapp_no { get; set; }
        public string vehicle_type { get; set; }
        public string vehicle_registration_no { get; set; }
        public string loan_purpose { get; set; }
        public string remark { get; set; }

    }

    public class CustomerDtlRequest1
    {

        public string APPLICATION_ID { get; set; }
        public string NAME { get; set; }
        public string FATHER_NAME { get; set; }
        public string MOTHER_NAME { get; set; }
        public string DOB { get; set; }
        public string GENDER { get; set; }
        public string ADDRESS { get; set; }
        public int PINCODE { get; set; }
        public string LANDMARK { get; set; }
        public string HOME_DISTANCE { get; set; }
        public string JOB_TITLE { get; set; }
        public string OFFICE_ADDRESS { get; set; }
        public string OFFICE_CONTACT_NUMBER { get; set; }
        public int OFFICE_PINCODE { get; set; }
        public string MONTHLY_INCOME { get; set; }
        public string MONTHLY_FAMILY_INCOME { get; set; }
        public string HOME_CATEGORY { get; set; }
        public string EMAIL { get; set; }
        public string EMPLOYMENT_CATEGORY { get; set; }
        public string employment_Sector { get; set; }
        public string office_name { get; set; }
        public string add_contact_no { get; set; }
        public string cut_whatsapp_no { get; set; }
        public string vehicle_type { get; set; }
        public string vehicle_registration_no { get; set; }
        public string loan_purpose { get; set; }
        public string remark { get; set; }

    }



    public class NomineeRequest
    {
        public string APPLICATION_ID { get; set; }
        public string NAME { get; set; }
        public string NOMINEE_NAME { get; set; }
        public string NOMINEE_ADDRESS { get; set; }
        public int NOMINEE_PINCODE { get; set; }
        public string NOMINEE_DOB { get; set; }
        public string GENDER { get; set; }
        public string RELATIONSHIP { get; set; }
    }

    public class QuestionRequest
    {
        public string Application_Id { get; set; }

        public string Question1 { get; set; }
        public string Question2 { get; set; }
        public string Question3 { get; set; }
        public string Question4 { get; set; }
        public string Question5 { get; set; }
        public string Question6 { get; set; }
        public string Question7 { get; set; }
        public string Question8 { get; set; }
        public string Question9 { get; set; }
        public string Question10 { get; set; }
        public string Question11 { get; set; }

    }
    public class CustMobileRequest
    {
        public string Mobile_No { get; set; }
        public string cust_id { get; set; }
    }
}
