using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class DuedateChangeExternalRequest
    {


    }
   
public class TemplatesRequest
{
    public object template_values { get; set; }
    public object signers { get; set; }
  //  public SignCoordinates sign_coordinates { get; set; }
    public object sign_coordinates { get; set; }

}
    public class GetdocumentRequest
    {
        public string document_id { get; set; }
    }

   // public class SignCoordinates
   // {
        //        [JsonProperty("7907714368")]
        //        public _7907714368 _7907714368 { get; set; }

   // }
    //public class _7907714368
    //{
    //    [JsonProperty("1")]
    //    public List<_1> _1 { get; set; }

    //    [JsonProperty("2")]
    //    public List<_2> _2 { get; set; }
    //}
//    public class _1
//    {
//        public double llx { get; set; }
//    public int lly { get; set; }
//    public double urx { get; set; }
//    public int ury { get; set; }
//}

//public class _2
//    {
//        public double llx { get; set; }
//public int lly { get; set; }
//public double urx { get; set; }
//public int ury { get; set; }
//    }

//    public class Signer
//{
//        //public string identifier { get; set; }
        //public string name { get; set; }
        //public string reason { get; set; }
   // }

//public class TemplateValues
//{
        //public string agreementDate { get; set; }
        //public string name { get; set; }
        //public string bname { get; set; }
        //public string address { get; set; }
        //public string loanAmount { get; set; }
        //public string loanDate { get; set; }
        //public string interestRate { get; set; }
        //public string tenure { get; set; }
        //public string processingFee { get; set; }
        //public string odRate { get; set; }
        //public string bounceCharge { get; set; }
        //public string totInterest { get; set; }
        //public string totintchg { get; set; }
        //public string totamount { get; set; }
        //public string otherupfrontchg { get; set; }
        //public string otherchgs { get; set; }
        //public string netdisbursed { get; set; }
        //public string totemi { get; set; }
        //public string apr { get; set; }
        //public string noofrepayinstall { get; set; }
        //public string prfeert { get; set; }
        //public string BranchCode { get; set; }
        //public int ApplicationNo { get; set; }
        //public string ApplicationDate { get; set; }
        //public string SanctionDate { get; set; }
        //public string CustomerID { get; set; }
        //public string ApplicantName { get; set; }
        //public string PresentAddress { get; set; }
        //public string PermenantAddress { get; set; }
        //public string PhoneNo { get; set; }
        //public string EmailID { get; set; }
        //public string Type { get; set; }
        //public string Amount { get; set; }
        //public string LoanTenure { get; set; }
        //public string InterestType { get; set; }
        //public string Interest { get; set; }
        //public string Periodicity { get; set; }
        //public string Security { get; set; }
        //public string Installment { get; set; }
        //public string EMI { get; set; }
        //public string InsuranceAmount { get; set; }
        //public string ProcessingFee { get; set; }
        //public string UpfrontFees { get; set; }
        //public string Balance { get; set; }
        //public string totprinciple { get; set; }
        //public string emailaddress { get; set; }
        //public string creditlinked { get; set; }
        //public string emiamount { get; set; }
        //public string dueday { get; set; }
        //public string Accno { get; set; }
        //public string ifsc { get; set; }
        //public string bnkname { get; set; }
        //public string place { get; set; }
        //public string mobile { get; set; }
        //public string regmobile { get; set; }
        //public string purpose { get; set; }
        //public string type { get; set; }
        //public string dueDate1 { get; set; }
        //public string principle1 { get; set; }
        //public string Interest1 { get; set; }
        //public string emi1 { get; set; }
        //public string outstanding1 { get; set; }
        //public string dueDate2 { get; set; }
        //public string principle2 { get; set; }
        //public string Interest2 { get; set; }
        //public string emi2 { get; set; }
        //public string outstanding2 { get; set; }
        //public string dueDate3 { get; set; }
        //public string principle3 { get; set; }
        //public string Interest3 { get; set; }
        //public string emi3 { get; set; }
        //public string outstanding3 { get; set; }
        //public string dueDate4 { get; set; }
        //public string principle4 { get; set; }
        //public string Interest4 { get; set; }
        //public string emi4 { get; set; }
        //public string outstanding4 { get; set; }
        //public string dueDate5 { get; set; }
        //public string principle5 { get; set; }
        //public string Interest5 { get; set; }
        //public string emi5 { get; set; }
        //public string outstanding5 { get; set; }
        //public string dueDate6 { get; set; }
        //public string principle6 { get; set; }
        //public string Interest6 { get; set; }
        //public string emi6 { get; set; }
        //public string outstanding6 { get; set; }
        //public string dueDate7 { get; set; }
        //public string principle7 { get; set; }
        //public string Interest7 { get; set; }
        //public string emi7 { get; set; }
        //public string outstanding7 { get; set; }
        //public string dueDate8 { get; set; }
        //public string principle8 { get; set; }
        //public string Interest8 { get; set; }
        //public string emi8 { get; set; }
        //public string outstanding8 { get; set; }
        //public string dueDate9 { get; set; }
        //public string principle9 { get; set; }
        //public string Interest9 { get; set; }
        //public string emi9 { get; set; }
        //public string outstanding9 { get; set; }
        //public string dueDate10 { get; set; }
        //public string principle10 { get; set; }
        //public string Interest10 { get; set; }
        //public string emi10 { get; set; }
        //public string outstanding10 { get; set; }
        //public string dueDate11 { get; set; }
        //public string principle11 { get; set; }
        //public string Interest11 { get; set; }
        //public string emi11 { get; set; }
        //public string outstanding11 { get; set; }
        //public string dueDate12 { get; set; }
        //public string principle12 { get; set; }
        //public string Interest12 { get; set; }
        //public string emi12 { get; set; }
        //public string outstanding12 { get; set; }
   // }


    
}