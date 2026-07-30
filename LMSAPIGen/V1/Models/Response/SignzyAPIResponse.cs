using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class SignzyAPIResponse
    {

    }
    ///Signzy Login Response
    public class SignzyloginAPIResponse
    {
        public string id { get; set; }
        public string ttl { get; set; }
        public string created { get; set; }
        public string userId { get; set; }
    }
    ///Signzy Login Response

    ///Pan AADhar Link Response
    public class SignzyAadharPANResponse
    {
        public string service { get; set; }
        public string itemId { get; set; }
        public string task { get; set; }
        public APLEssentials essentials { get; set; }
        public string accessToken { get; set; }
        public string id { get; set; }
        public APLResponse response { get; set; }
    }
    public class APLEssentials
    {
        public string name { get; set; }
        public string number { get; set; }
        public string uid { get; set; }
        public string fuzzy { get; set; }
        public string panStatus { get; set; }
    }

    public class APLResponse
    {
        public APLResult result { get; set; }
    }

    public class APLResult
    {
        public object linked { get; set; }
        public string uid { get; set; }
        public string message { get; set; }
        public string code { get; set; }
    }
    ///Pan AADhar Link Response

    ///IdentitiesFlow Response
    public class IdentitiesFlowResponse
    {
        public string type { get; set; }
        public string email { get; set; }
        public string callbackUrl { get; set; }
        public List<string> images { get; set; }
        public List<object> autoRecognition { get; set; }
        public List<object> verification { get; set; }
        public List<object> forgeryCheck { get; set; }
        public string accessToken { get; set; }
        public string id { get; set; }
        public string patronId { get; set; }
    }
    ///IdentitiesFlow Response  

    

    public class PANExtractionResponse
    {
        public PANEssentials essentials { get; set; }
        public string id { get; set; }
        public string patronId { get; set; }
        public List<string> task { get; set; }
        public PResult result { get; set; }
    }
    public class PANEssentials
    {
        public string number { get; set; }
        public string returnIndividualTaxComplianceInfo { get; set; }
    }
    public class PResult
    {
        public string name { get; set; }
        public string number { get; set; }
        public string typeOfHolder { get; set; }
        public bool isIndividual { get; set; }
        public bool isValid { get; set; }
        public string firstName { get; set; }
        public string middleName { get; set; }
        public string lastName { get; set; }
        public string title { get; set; }
        public string panStatus { get; set; }
        public string panStatusCode { get; set; }
        public string aadhaarSeedingStatus { get; set; }
        public string aadhaarSeedingStatusCode { get; set; }
        public string lastUpdatedOn { get; set; }
    }
    //public class PANExtractionResponse
    //{
    //    public string service { get; set; }
    //    public string itemId { get; set; }
    //    public string task { get; set; }
    //    public PANEssentials essentials { get; set; }
    //    public string accessToken { get; set; }
    //    public string id { get; set; }
    //    public PResponse response { get; set; }
    //}
    //public class PANEssentials
    //{
    //}
    //public class PResponse
    //{
    //    public List<string> files { get; set; }
    //    public string type { get; set; }
    //    public object id { get; set; }
    //    public PANInstance instance { get; set; }
    //    public PResult result { get; set; }
    //}
    //public class PANInstance
    //{
    //}
    //public class PResult
    //{
    //    public string name { get; set; }
    //    public string fatherName { get; set; }
    //    public string dob { get; set; }
    //    public string number { get; set; }
    //    public PANSummary summary { get; set; }
    //}
    //public class PANSummary
    //{
    //    public string number { get; set; }
    //    public string name { get; set; }
    //    public string dob { get; set; }
    //    public string address { get; set; }
    //    public PANSplitAddresss splitAddress { get; set; }
    //    public string gender { get; set; }
    //    public string guardianName { get; set; }
    //    public string issueDate { get; set; }
    //    public string expiryDate { get; set; }
    //}
    //public class PANSplitAddresss
    //{
    //    public List<object> district { get; set; }
    //    public List<List<object>> state { get; set; }
    //    public List<object> city { get; set; }
    //    public string pincode { get; set; }
    //    public List<object> country { get; set; }
    //    public string addressLine { get; set; }
    //}


    public class AadharExtractionResponse
    {
        public string service { get; set; }
        public string itemId { get; set; }
        public string task { get; set; }
        public AEssentials essentials { get; set; }
        public string accessToken { get; set; }
        public string id { get; set; }
        public AResponse response { get; set; }
    }
    public class AEssentials
    {
    }
    public class AResponse
    {
        public List<object> files { get; set; }
        public object id { get; set; }
        public AInstance instance { get; set; }
        public AResult result { get; set; }
    }
    public class AInstance
    {
    }
    public class AResult
    {
        public string uid { get; set; }
        public string vid { get; set; }
        public string name { get; set; }
        public string yob { get; set; }
        public string dob { get; set; }
        public string pincode { get; set; }
        public string address { get; set; }
        public string gender { get; set; }
        public ASplitAddress splitAddress { get; set; }
        public string uidHash { get; set; }
        public ASummary summary { get; set; }
        public string validBackAndFront { get; set; }
        public string dateOfBirth { get; set; }
    }





    public class ASummary
    {
        public string number { get; set; }
        public string name { get; set; }
        public string dob { get; set; }
        public string address { get; set; }
        public ASplitAddress splitAddress { get; set; }
        public string gender { get; set; }
        public string guardianName { get; set; }
        public string issueDate { get; set; }
        public string expiryDate { get; set; }
        public string dateOfBirth { get; set; }
    }
    public class ASplitAddress
    {
        public List<object> district { get; set; }
        public List<List<object>> state { get; set; }
        public List<object> city { get; set; }
        public string pincode { get; set; }
        public List<string> country { get; set; }
        public string addressLine { get; set; }
    }


   

    public class ImageUploadResponse
    {
        public File file { get; set; }
    }
    public class File
    {
        public string id { get; set; }
        public string filetype { get; set; }
        public string size { get; set; }
        public string directURL { get; set; }
        public string @protected { get; set; }
    }
    public class ImageDownloadResponse
    {
        public File file { get; set; }
    }
    public class NameMatchResponse
    {
        public NameMatchResult result { get; set; }
    }
    public class NameMatchResult
    {
        public string name1_vs_name2_matchResult { get; set; }
        public object name1_vs_name2_matchScore { get; set; }
        public string name1_vs_name2_matchReason { get; set; }
    }
    

    public class FaceMatchResponse
    {
        public FaceMatchEssentials essentials { get; set; }
        public string id { get; set; }
        public string patronId { get; set; }
        public FaceMatchResult result { get; set; }
    }
    public class FaceMatchEssentials
    {
        public string firstImage { get; set; }
        public string secondImage { get; set; }
    }

    public class MaskDetection
    {
        public string maskDetected { get; set; }
        public string confidence { get; set; }
        public string url { get; set; }
    }

    public class FaceMatchResult
    {
        public string verified { get; set; }
        public string message { get; set; }
        public string matchPercentage { get; set; }
        public List<MaskDetection> maskDetections { get; set; }
    }
    public class MaskUIDResponse
    {
        public string service { get; set; }
        public string itemId { get; set; }
        public string task { get; set; }
        public MaskEssentials essentials { get; set; }
        public string accessToken { get; set; }
        public string id { get; set; }
        public MaskResponse response { get; set; }
    }
    public class MaskEssentials
    {
        public string url { get; set; }
    }

    public class MaskResponse
    {
        public MaskUIDResult result { get; set; }
    }

    public class MaskUIDResult
    {
        public List<string> maskedImages { get; set; }
    }

   

}
