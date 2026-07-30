using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class ExternalResponse
    {
        public string requestId { get; set; }
        public ResultOTP result { get; set; }
        public int statusCode { get; set; }
        //public string requestId { get; set; }

        //public List<ExternalProperties> result { get; set; } 
        //public int statusCode { get; set; }

    }
    public class ExternalResponse0 : BaseResponse
    {

        public string outputmsg { get; set; }

    }
    public class ResultOTP
    {
        public string message { get; set; }
    }

    public class ExternalResponse1
    {
        public string requestId { get; set; }
        public Result result { get; set; }
        public int statusCode { get; set; }
    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Address
    {
        public SplitAddress splitAddress { get; set; }
        public string combinedAddress { get; set; }
    }

    public class DataFromAadhaar
    {
        public string generatedDateTime { get; set; }
        public string maskedAadhaarNumber { get; set; }
        public string name { get; set; }
        public string dob { get; set; }
        public string gender { get; set; }
        public string mobileHash { get; set; }
        public object emailHash { get; set; }
        public string fatherName { get; set; }
        public string husbandName { get; set; }
        public string relativeName { get; set; }
        public Address address { get; set; }
        public string image { get; set; }
        public string maskedVID { get; set; }
        public string file { get; set; }
    }

    public class Result
    {
        public DataFromAadhaar dataFromAadhaar { get; set; }
        public string message { get; set; }
        public string shareCode { get; set; }
    }



    public class SplitAddress
    {
        public string houseNumber { get; set; }
        public string street { get; set; }
        public object landmark { get; set; }
        public string subdistrict { get; set; }
        public string district { get; set; }
        public string vtcName { get; set; }
        public object location { get; set; }
        public string postOffice { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string pincode { get; set; }
    }





    public class ExternalResponse2

    {
        public int statusCode { get; set; }
        public string requestId { get; set; }
        public Result1 result { get; set; }
    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Result1
    {
        public double matchScore { get; set; }
        public string match { get; set; }
        public double confidence { get; set; }
        public string reviewNeeded { get; set; }
    }



    public class ExternalResponse3

    {
        public string requestId { get; set; }
        public Result2 result { get; set; }
        public int statusCode { get; set; }

    }
        // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
        public class Address1
        {
            public string buildingName { get; set; }
            public string locality { get; set; }
            public string streetName { get; set; }
            public string pinCode { get; set; }
            public string city { get; set; }
            public string state { get; set; }
            public string country { get; set; }
        }

        public class AuthorizedSignatory
        {
            public string pan { get; set; }
            public string name { get; set; }
            public string firstName { get; set; }
            public string middleName { get; set; }
            public string lastName { get; set; }
            public string gender { get; set; }
            public object aadhaarLinked { get; set; }
            public string dob { get; set; }
            public string mobileNo { get; set; }
            public string emailId { get; set; }
            public Address1 address { get; set; }
        }

        public class ProfileMatch
        {
            public string parameter { get; set; }
            public double matchScore { get; set; }
            public bool matchResult { get; set; }
        }

        public class Result2
        {
            public string pan { get; set; }
            public string name { get; set; }
            public string firstName { get; set; }
            public string middleName { get; set; }
            public string lastName { get; set; }
            public string gender { get; set; }
            public bool aadhaarLinked { get; set; }
            public bool aadhaarMatch { get; set; }
            public string dob { get; set; }
            public Address1 address { get; set; }
            public object mobileNo { get; set; }
            public object emailId { get; set; }   
            public List<ProfileMatch> profileMatch { get; set; }
            public AuthorizedSignatory authorizedSignatory { get; set; }
            public string status { get; set; }
            public string issueDate { get; set; }
            public bool isSalaried { get; set; }
            public bool isDirector { get; set; }
            public bool isSoleProp { get; set; }
        }
    public class ExternalResponse4
    {
        public int statusCode { get; set; }
        public string requestId { get; set; }
        public Result3 result { get; set; }

    }
    public class Result3
    {
        public double score { get; set; }
        public bool result { get; set; }
    }

    //public class ExternalResponse5
    //{
    //    public string requestId { get; set; }
    //    public List<Result5> result { get; set; }
    //    public int statusCode { get; set; }
    //    public ClientData5 clientData { get; set; }

    //}
    //public class Result5
    //{
    //    public Details details { get; set; }
    //    public string type { get; set; }
    //}
    //public class Aadhaar5
    //{
    //    public string value { get; set; }
    //    public string isMasked { get; set; }
    //}
    //public class ClientData5
    //{
    //    public string caseId { get; set; }
    //}
    //public class Details
    //{
    //    public Aadhaar5 aadhaar { get; set; }
    //    public Dob dob { get; set; }
    //    public Father father { get; set; }
    //    public Gender gender { get; set; }
    //    public Mother mother { get; set; }
    //    public Name name { get; set; }
    //    public Yob yob { get; set; }
    //    public ImageUrl5 imageUrl { get; set; }
    //    public Qr qr { get; set; }
    //    public Address5 address { get; set; }
    //    public Pin pin { get; set; }
    //    public Husband husband { get; set; }
    //    public AddressSplit addressSplit { get; set; }
    //    public Phone phone { get; set; }
    //}
    //public class Dob
    //{
    //    public string value { get; set; }
    //}
    //public class Father
    //{
    //    public string value { get; set; }
    //}

    //public class Gender
    //{
    //    public string value { get; set; }
    //}

    //public class ImageUrl5
    //{
    //    public string value { get; set; }
    //}

    //public class Mother
    //{
    //    public string value { get; set; }
    //}
    //public class Name
    //{
    //    public string value { get; set; }
    //}

    //public class Qr
    //{
    //    public string value { get; set; }
    //}
    //public class Yob
    //{
    //    public string value { get; set; }
    //}
    //public class Pin
    //{
    //    public string value { get; set; }
    //}
    //public class Husband
    //{
    //    public string value { get; set; }
    //}
    //public class Address5
    //{
    //    public string value { get; set; }
    //}
    //public class AddressSplit
    //{
    //    public string careOf { get; set; }
    //    public string houseNumber { get; set; }
    //    public string city { get; set; }
    //    public string line1 { get; set; }
    //    public string line2 { get; set; }
    //    public string street { get; set; }
    //    public string locality { get; set; }
    //    public string landmark { get; set; }
    //    public string district { get; set; }
    //    public string state { get; set; }
    //    public string pin { get; set; }
    //}
    //public class Phone
    //{
    //    public string value { get; set; }
    //}

    public class ExternalResponse6
    {
        public string requestId { get; set; }
        public Result6 result { get; set; }
        public int statusCode { get; set; }

    }
    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Aadhaar
    {
        public string value { get; set; }
        public double confidence { get; set; }
    }
    public class AdditionalDetails
    {
        public InputMaskStatus inputMaskStatus { get; set; }
        public bool outputMaskStatus { get; set; }
        public string verhoeffCheck { get; set; }
        public object qr { get; set; }
        public object barcode { get; set; }
        public AddressSplit addressSplit { get; set; }
        public CareOfDetails careOfDetails { get; set; }
    }
    public class Address6
    {
        public string value { get; set; }
        public double confidence { get; set; }
    }
    public class AddressSplit
    {
        public string building { get; set; }
        public string city { get; set; }
        public string district { get; set; }
        public string pin { get; set; }
        public string floor { get; set; }
        public string house { get; set; }
        public string locality { get; set; }
        public string state { get; set; }
        public string street { get; set; }
        public string complex { get; set; }
        public string landmark { get; set; }
        public string untagged { get; set; }
    }

    public class CareOfDetails
    {
        public string relation { get; set; }
        public string name { get; set; }
    }
    public class Document
    {
        public string documentType { get; set; }
        public string subType { get; set; }
        public int pageNo { get; set; }
        public OcrData ocrData { get; set; }
        public AdditionalDetails additionalDetails { get; set; }
        public List<QualityCheck> qualityChecks { get; set; }
        public string documentLink { get; set; }
    }
    public class InputMaskStatus
    {
        public String isMasked { get; set; }
        public object maskedBy { get; set; }
        public object confidence { get; set; }
    }
    public class Name
    {
        public string value { get; set; }
        public double confidence { get; set; }
    }
    public class OcrData
    {
        public Aadhaar aadhaar { get; set; }
        public Address6 address { get; set; }
        public Name name { get; set; }
        public Phone phone { get; set; }
        public Pin pin { get; set; }
        public Vid vid { get; set; }
        public Dob dob { get; set; }
        public Father father { get; set; }
        public Gender gender { get; set; }
        public Husband husband { get; set; }
        public Mother mother { get; set; }
       // public Name name { get; set; }
        //public Vid vid { get; set; }
        public Yob yob { get; set; }
        public Doi doi { get; set; }
        public Pan pan { get; set; }
    }
    public class Doi
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class Pan
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class Phone
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class Pin
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class QualityCheck
    {
        public double score { get; set; }
        public bool flag { get; set; }
        public string type { get; set; }
    }
    public class Result6
    {
        public List<Document> documents { get; set; }
        public byte[] fileBase64 { get; set; }
    }
    public class Vid
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }

    public class Dob
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class Father
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }

    public class Gender
    {
        public string value { get; set; }
        public double confidence { get; set; }
    }

    public class Husband
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class Mother
    {
        public string value { get; set; }
        public int confidence { get; set; }
    }
    public class Yob
    {
        public string value { get; set; }
        public double confidence { get; set; }
    }



    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    //public class Aadhaar
    //{
    //    public string value { get; set; }
    //    public double confidence { get; set; }
    //}
    //public class Aadhaar6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}
    //public class AdditionalDetails
    //{
    //    public InputMaskStatus inputMaskStatus { get; set; }
    //    public bool outputMaskStatus { get; set; }
    //    public bool verhoeffCheck { get; set; }
    //    public object qr { get; set; }
    //    public object barcode { get; set; }
    //    public AddressSplit6 addressSplit { get; set; }
    //    public CareOfDetails careOfDetails { get; set; }
    //}

    //public class Address6
    //{
    //    public string value { get; set; }
    //    public double confidence { get; set; }
    //}

    //public class AddressSplit6
    //{
    //    public string building { get; set; }
    //    public string city { get; set; }
    //    public string district { get; set; }
    //    public string pin { get; set; }
    //    public string floor { get; set; }
    //    public string house { get; set; }
    //    public string locality { get; set; }
    //    public string state { get; set; }
    //    public string street { get; set; }
    //    public string complex { get; set; }
    //    public string landmark { get; set; }
    //    public string untagged { get; set; }
    //}

    //public class CareOfDetails
    //{
    //    public string relation { get; set; }
    //    public string name { get; set; }
    //}

    //public class Document
    //{
    //    public string documentType { get; set; }
    //    public string subType { get; set; }
    //    public int pageNo { get; set; }

    //    public OcrData6 ocrData { get; set; }
    //    public AdditionalDetails additionalDetails { get; set; }
    //    public List<QualityCheck> qualityChecks { get; set; }
    //    public string documentLink { get; set; }
    //}

    //public class InputMaskStatus
    //{
    //    public bool isMasked { get; set; }
    //    public object maskedBy { get; set; }
    //    public object confidence { get; set; }
    //}

    //public class Name6
    //{
    //    public string value { get; set; }
    //    public double confidence { get; set; }
    //}

    ////public class OcrData
    ////{
    ////    public Aadhaar aadhaar { get; set; }
    ////    public Address6 address { get; set; }
    ////    public Name6 name { get; set; }
    ////    public Phone6 phone { get; set; }
    ////    public Pin6 pin { get; set; }
    ////    public Vid vid { get; set; }
    ////}
    //public class OcrData6
    //{
    //    public Aadhaar6 aadhaar { get; set; }
    //    public Address6 address { get; set; }
    //    public Name6 name { get; set; }
    //    public Phone6 phone { get; set; }
    //    public Pin6 pin { get; set; }
    //    public Vid vid { get; set; }
    //}

    //public class Phone6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}

    //public class Pin6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}

    //public class QualityCheck
    //{
    //    public double score { get; set; }
    //    public bool flag { get; set; }
    //    public string type { get; set; }
    //}

    //public class Result6
    //{
    //    public List<Document> documents { get; set; }
    //}
    //public class Vid
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}

    //public class Dob6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}
    //public class Father6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}
    //public class Gender6
    //{
    //    public string value { get; set; }
    //    public double confidence { get; set; }
    //}

    //public class Husband6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}
    //public class Mother6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}

    //public class Vid6
    //{
    //    public string value { get; set; }
    //    public int confidence { get; set; }
    //}

    //public class Yob6
    //{
    //    public string value { get; set; }
    //    public double confidence { get; set; }
    //}

    public class ExternalKycResponse : BaseResponse
    {
        public List<ExternalProperties> ExternalDetails;
    }
    public class ExternalKycImageResponse : BaseResponse
    {
        public List<ExternalImageProperties> ExternalImageDetails;
    }
    public class ExternalKycReportResponse : BaseResponse
    {
        public List<ExternalReportProperties> ExternalReport;
    }
}



