using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LMSAPIGen.V1.Models.Request
{
    public class SignzyAPIRequest
    {
    }

    public class SignzyloginApiRequest
    {
        public string username { get; set; }
        public string password { get; set; }

    }
    public class SignzyAadharPANRequest
    {
        public string service { get; set; }
        public string itemId { get; set; }
        public string task { get; set; }
        public string accessToken { get; set; }
        public Essentials essentials { get; set; }
    }
    public class Essentials
    {
        public string number { get; set; }
        public string uid { get; set; }
    }
    public class IdentitiesFlowRequest
    {
        public string type { get; set; }
        public string email { get; set; }
        public string callbackUrl { get; set; }
        public List<string> images { get; set; }
    }   
  
    public class PANExtractionRequest
    {
        public List<string> task { get; set; }
        public EEssentials essentials { get; set; }
        //public string service { get; set; }
        //public string itemId { get; set; }
        //public string task { get; set; }
        //public string accessToken { get; set; }
        //public EEssentials essentials { get; set; }
    }
    public class EEssentials
    {
        public string number { get; set; }
        public string returnIndividualTaxComplianceInfo { get; set; }
    }
    public class AadharExtractionRequest
    {
        public string service { get; set; }
        public string itemId { get; set; }
        public string task { get; set; }
        public string accessToken { get; set; }
        public EEssentials essentials { get; set; }
    }
    public class ImageUploadRequest
    {
        public IFormFile file { get; set; }
        public string ttl { get; set; }
        //public byte[] base64String { get; set; }
        //public string mimetype { get; set; }
        //public string ttl { get; set; }
    }
    public class ImageDownloadRequest
    {
        public string id { get; set; }
        public string url { get; set; }
    }
    public class NameMatchRequest
    {
        public string task { get; set; }
        public NmEssentials essentials { get; set; }
    }
    public class NmEssentials
    {
        public NameBlock nameBlock { get; set; }
    }

    public class NameBlock
    {
        public string name1 { get; set; }
        public string name2 { get; set; }
    }    

    public class FaceMatchRequest
    {
        public FcEssentials essentials { get; set; }
    }
    public class FcEssentials
    {
        public string firstImage { get; set; }
        public string secondImage { get; set; }
        public string threshold { get; set; }
        public string alignHorizontally { get; set; }
        public List<string> detectMask { get; set; }
    }   

    public class MaskUIDRequest
    {
        public string service { get; set; }
        public string itemId { get; set; }
        public string task { get; set; }
        public string accessToken { get; set; }
        public MaskUIDEssentials essentials { get; set; }
    }
    public class MaskUIDEssentials
    {
        public string url { get; set; }
    }
}
