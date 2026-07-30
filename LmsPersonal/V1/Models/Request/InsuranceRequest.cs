using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPI.V1.Models.Request
{
    public class InsuranceRequest
    {    
            #region Declaration
           
            [JsonProperty("ApplicationID")]
            public int Applicationid { get; set; }

          
            [JsonProperty("LoanID")]
            public int LOAN_ID { get; set; }


            [Required(ErrorMessage = "Customer id is required")]            
            [JsonProperty("CustomerID")]
            public string CUSTOMERID { get; set; }

                
            [JsonProperty("CUSTOMERDOB")]
            public DateTime CUSTOMERDOB { get; set; }


               
            [JsonProperty("NomineeName")]
            public string NOMINEENAME { get; set; }

                   
            [JsonProperty("NomineeRelation")]
            public Int32 NOMINEERELATION { get; set; }

                
            [JsonProperty("NomineeDOB")]
            public DateTime NOMINEEDOB { get; set; }

           
            [JsonProperty("NomineeGender")]
            public Int32 NOMINEEGENDER { get; set; }

          
            [JsonProperty("GuardianName")]
            public string GUARDIANNAME { get; set; }

                    
            [JsonProperty("GuardianRelation")]
            public Int32 GUARDIAN_RELATION { get; set; }

          
            [JsonProperty("GuardianPhone")]
            public string GUARDIAN_PHONE { get; set; }

           
            [JsonProperty("GuardianDOB")]
            public DateTime GUARDIAN_DOB { get; set; }

             
            [JsonProperty("InsuranceNo")]
            public string INSURANCE_NO { get; set; }

            [JsonProperty("NomineeAddress")]
            public string NomineeAddress { get; set; }

            [JsonProperty("NomineePinCode")]
            public string NomineePinCode { get; set; }


            [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid Insurance Amount")]
            [JsonProperty("InsuranceAmt")]
            public decimal INSURANCE_AMOUNT { get; set; }

           
            [RegularExpression(Constants.Strings.decimalFormat, ErrorMessage = "Please use valid GST Amount")]
            [JsonProperty("GstAmount")]
            public decimal GST_AMOUNT { get; set; }

        [JsonProperty("FatherName")]
        public string FatherName { get; set; }


        [JsonProperty("Address")]
        public string Address { get; set; }

        [JsonProperty("CustPin")]
        public string CustPin { get; set; }

        [JsonProperty("LandMark")]
        public string LandMark { get; set; }

        [JsonProperty("HomeDistance")]
        public string HomeDistance { get; set; }

        [JsonProperty("HouseCategory")]
        public string HouseCategory { get; set; }

        [JsonProperty("EmploymentSector")]
        public string EmploymentSector { get; set; }

        [JsonProperty("EmploymentCategory")]
        public string EmploymentCategory { get; set; }

        [JsonProperty("JobTitle")]
        public string JobTitle { get; set; }

        [JsonProperty("CompanyName")]
        public string CompanyName { get; set; }

        [JsonProperty("OfficeContact")]
        public string OfficeContact { get; set; }

        [JsonProperty("OfficeAddress")]
        public string OfficeAddress { get; set; }

        [JsonProperty("OfficePin")]
        public string OfficePin { get; set; }

        [JsonProperty("MonthlyIncome")]
        public string MonthlyIncome { get; set; }

        [JsonProperty("MonthlyFamilyIncome")]
        public string MonthlyFamilyIncome { get; set; }

        [JsonProperty("CustPan")]
        public string CustPan { get; set; }

    

        #endregion

    }   
}
