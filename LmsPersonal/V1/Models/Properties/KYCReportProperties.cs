using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class KYCReportProperties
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
    public class KYCReportPhotoProperties
    {
        public byte[] CUST_PHOTO { get; set; }
        public byte[] PAN_PHOTO { get; set; }
        public byte[] AADHAR_PHOTO1 { get; set; }
        public byte[] AADHAR_PHOTO2 { get; set; }

    }
    public class ThirdPartyInfoProperties
    {
        public string VENDORNAME { get; set; }
        public string VENDORADDRESS { get; set; }
        public string PURPOSE { get; set; }


    }

}
