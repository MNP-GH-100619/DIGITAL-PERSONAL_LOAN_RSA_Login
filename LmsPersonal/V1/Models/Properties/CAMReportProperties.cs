using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LmsPersonal.V1.Models.Properties
{
    public class CAMReportProperties
    {


    }
    public class CAMApplicationProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerId")]
        public string customer_id { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("ProductName")]
        public string product { get; set; }
        [JsonProperty("Scheme")]
        public string scheme_name { get; set; }
        [JsonProperty("LoanPurpose")]
        public string purpose { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime loandate { get; set; }
        [JsonProperty("Branch")]
        public string branchname { get; set; }
        [JsonProperty("State")]
        public string statename { get; set; }
        [JsonProperty("ApplicationId")]
        public string application_id { get; set; }
    }
    public class CAMLoanProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("LoanDate")]
        public DateTime loandate { get; set; }
        [JsonProperty("CSEName")]
        public string csename { get; set; }
        [JsonProperty("SchemeName")]
        public string scheme_name { get; set; }
        [JsonProperty("BranchName")]
        public string branch_name { get; set; }
        [JsonProperty("LoanAmount")]
        public decimal loan_amount { get; set; }
        [JsonProperty("Tenure")]
        public decimal tenure { get; set; }

        [JsonProperty("InterestRate")]
        // public decimal interest_rate { get; set; }
        public decimal maxroi { get; set; }
        [JsonProperty("EstimatedIncome")]
        public decimal EstimatedIncome { get; set; }
        [JsonProperty("EstimatedEmi")]
        public decimal EstimatedEmi { get; set; }
        [JsonProperty("BureauScore")]
        public decimal BureauScore { get; set; }
        [JsonProperty("BureauName")]
        public string BureauName { get; set; }
        [JsonProperty("EmiAmount")]
        public decimal EmiAmount { get; set; }
        [JsonProperty("ProcessFee")]
        public decimal ProcessFee { get; set; }
        [JsonProperty("InsuranceAmount")]
        public decimal InsuranceAmount { get; set; }
        [JsonProperty("TotAmt")]
        public decimal TotAmt { get; set; }
        [JsonProperty("Emidate")]
        public DateTime Emidate { get; set; }
    }
    public class CAMBankProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerId")]
        public string customer_id { get; set; }
        [JsonProperty("BankName")]
        public string bank_name { get; set; }
        [JsonProperty("AccountNo")]
        public string account_no { get; set; }
        [JsonProperty("AccountHolder")]
        public string account_holder { get; set; }
        [JsonProperty("AccountName")]
        public string account_name { get; set; }
        [JsonProperty("IFSCCode")]
        public string ifsc_code { get; set; }
    }
    public class CAMIdentityProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("IdentityName")]
        public string identity_name { get; set; }
        [JsonProperty("IdentityNo")]
        public string id_number { get; set; }

    }
    public class CAMNomineeProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("NomineeName")]
        public string nomname { get; set; }
        [JsonProperty("NomAddress")]
        public string nomaddress { get; set; }
        [JsonProperty("NomRelation")]
        public string nomrelation { get; set; }
        [JsonProperty("NomPincode")]
        public string nompincode { get; set; }
        [JsonProperty("NomDob")]
        public string nomdob { get; set; }
        [JsonProperty("NomGender")]
        public string nomgender { get; set; }
    }
    public class CAMEmploymentProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("EmpSector")]
        public string empsector { get; set; }
        [JsonProperty("EmpCategory")]
        public string empcategory { get; set; }
        [JsonProperty("JobTitle")]
        public string jobtitle { get; set; }
        [JsonProperty("CompName")]
        public string compname { get; set; }
        [JsonProperty("OfficeAddr")]
        public string officeaddr { get; set; }
        [JsonProperty("OfficeContactno")]
        public string officecontactno { get; set; }
        [JsonProperty("OfficePincode")]
        public string officepincode { get; set; }
        [JsonProperty("OfficeLandmark")]
        public string officelandmark { get; set; }
        [JsonProperty("OfficePostOffice")]
        public string officepostoffice { get; set; }
        [JsonProperty("OfficeDistrict")]
        public string officedistrict { get; set; }
        [JsonProperty("OfficeState")]
        public string officestate { get; set; }
        [JsonProperty("OfficeCurDur")]
        public string officecurraddrdur { get; set; }
       
    }
    public class CAMIncomeProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerName")]
        public string customername { get; set; }
        [JsonProperty("IncomeType")]
        public string incometype { get; set; }
        [JsonProperty("MonthlyIncome")]
        public string monthlyincome { get; set; }
        [JsonProperty("MonthlyFamIncome")]
        public string monthlyfamincome { get; set; }
    }
    public class CAMAddressProperties
    {

        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("FatherName")]
        public string fat_hus { get; set; }
        [JsonProperty("DOB")]
        public string date_of_birth { get; set; }
        [JsonProperty("Address")]
        public string address { get; set; }
        [JsonProperty("Landmark")]
        public string landmark { get; set; }
        [JsonProperty("Pincode")]
        public string pin_code { get; set; }
        [JsonProperty("Distance")]
        public string distance { get; set; }
        [JsonProperty("HouseCategory")]
        public string housecategory { get; set; }
        [JsonProperty("Gender")]
        public string gender { get; set; }
        [JsonProperty("PostOffice")]
        public string postoffice { get; set; }
        [JsonProperty("District")]
        public string district { get; set; }
        [JsonProperty("State")]
        public string state { get; set; }
        [JsonProperty("Mobile")]
        public string mobile { get; set; }
        [JsonProperty("Alternateno")]
        public string alternateno { get; set; }
        [JsonProperty("HouseName")]
        public string house_name { get; set; }
        [JsonProperty("Curraddrduration")]
        public string curraddrdur { get; set; }
        [JsonProperty("Currcityduration")]
        public string currcitydur { get; set; }

    }
    public class CAMKYCIdentityProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("aadharno")]
        public string aadharno { get; set; }
        [JsonProperty("panno")]
        public string panno { get; set; }

    }
    public class CAMKYCAddressProperties
    {
        [JsonProperty("LoanId")]
        public string loan_id { get; set; }
        [JsonProperty("CustomerName")]
        public string customer_name { get; set; }
        [JsonProperty("district")]
        public string district { get; set; }
        [JsonProperty("locality")]
        public string locality { get; set; }
        [JsonProperty("pincode")]
        public string pincode { get; set; }
        [JsonProperty("state")]
        public string state { get; set; }
        [JsonProperty("address")]
        public string address { get; set; }
    }
}
