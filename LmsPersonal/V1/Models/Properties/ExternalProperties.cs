using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class ExternalProperties
    {
      
            [JsonProperty("CustomerID")]
            public string CUST_ID { get; set; }

            [JsonProperty("CustomerName")]
            public string CUSTOMER_NAME { get; set; }

            //[JsonProperty("CustomerPhoto")]
            //public byte[] CUST_PHOTO { get; set; }

            //[JsonProperty("PanPHOTO")]
            //public byte[] PAN_PHOTO { get; set; }

            //[JsonProperty("AadharFrontTop")]
            //public byte[] AADHAR_FRNT_TOP { get; set; }

            //[JsonProperty("AadharFrontBottom")]
            //public byte[] AADHAR_FRNT_BOTTOM { get; set; }

            //[JsonProperty("AadharBack")]
            //public byte[] AADHAR_BACK { get; set; }

           [JsonProperty("AadharNumber")]
            public string AADHARNO { get; set; }
            [JsonProperty("DISTRICT")]
           public string DISTRICT { get; set; }

        [JsonProperty("Country")]
        public string country { get; set; }
        [JsonProperty("Locality")]
        public string LOCALITY { get; set; }

        [JsonProperty("PINCODE")]
        public string PINCODE { get; set; }

        [JsonProperty("STATE")]
        public string STATE { get; set; }
        [JsonProperty("STREET_NAME")]
        public string STREET_NAME { get; set; }
        [JsonProperty("GENDER")]
        public string GENDER { get; set; }
        [JsonProperty("IS_SALARIED")]
        public string IS_SALARIED { get; set; }
        [JsonProperty("ISSUE_DATE")]
        public string ISSUE_DATE { get; set; }
        [JsonProperty("MOBILE_NO")]
        public string MOBILE_NO { get; set; }

        [JsonProperty("PANNO")]
        public string PANNO { get; set; }

        [JsonProperty("ENTER_DATE")]
        public DateTime ENTER_DATE { get; set; }

    }

    public class ExternalImageProperties
    {
        [JsonProperty("CustomerPhoto")]
        public byte[] CUST_PHOTO { get; set; }
        [JsonProperty("PanPHOTO")]
        public string PAN_PHOTO { get; set; }

        [JsonProperty("AadharFrontTop")]
        public string AADHAR_FRNT_TOP { get; set; }

        [JsonProperty("AadharFrontBottom")]
        public string AADHAR_FRNT_BOTTOM { get; set; }

        [JsonProperty("AadharBack")]
        public string AADHAR_BACK { get; set; }

        //[JsonProperty("PanPHOTO")]
        //public byte[] PAN_PHOTO { get; set; }

        //[JsonProperty("AadharFrontTop")]
        //public byte[] AADHAR_FRNT_TOP { get; set; }

        //[JsonProperty("AadharFrontBottom")]
        //public byte[] AADHAR_FRNT_BOTTOM { get; set; }

        //[JsonProperty("AadharBack")]
        //public byte[] AADHAR_BACK { get; set; }


    }
    public class ExternalReportProperties
    {
        public string CUST_ID { get; set; }
        //public byte[] CUST_PHOTO { get; set; }
        //public byte[] PAN_PHOTO { get; set; }
        //public byte[] AADHAR_PHOTO1 { get; set; }
        //public byte[] AADHAR_PHOTO2 { get; set; }
        public string AADHARNO { get; set; }
        public string PANNO { get; set; }
        public string STATUS_ID { get; set; }
        public string ENTER_BY { get; set; }
        public DateTime ENTER_DATE { get; set; }
        public string VERIFIED_BY { get; set; }
        public DateTime VERIFIED_DATE { get; set; }
        public string REMARKS { get; set; }
        public string STATUS { get; set; }

    }
    //public class ExternalReportPropertiesReject
    //{
    //    public string CUST_ID { get; set; }
       
    //    public string AADHARNO { get; set; }
    //    public string PANNO { get; set; }
    //    public string STATUS_ID { get; set; }
    //    public string ENTER_BY { get; set; }
    //    public DateTime ENTER_DATE { get; set; }
    //    public string VERIFIED_BY { get; set; }
    //    public DateTime VERIFIED_DATE { get; set; }
    //    public string REMARKS { get; set; }
    //    [JsonProperty("CustomerPhoto")]
    //    public byte[] CUST_PHOTO { get; set; }
    //    [JsonProperty("PanPHOTO")]
    //    public string PAN_PHOTO { get; set; }

    //    [JsonProperty("AadharFrontTop")]
    //    public string AADHAR_FRNT_TOP { get; set; }

    //    [JsonProperty("AadharFrontBottom")]
    //    public string AADHAR_FRNT_BOTTOM { get; set; }

    //    [JsonProperty("AadharBack")]
    //    public string AADHAR_BACK { get; set; }

    //    public string STATUS { get; set; }

    //}

}


