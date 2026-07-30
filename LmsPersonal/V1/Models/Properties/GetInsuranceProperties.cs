using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class GetInsuranceProperties
    {
        public string LOAN_NO { get; set; }
        public decimal AMOUNT { get; set; }
        public string TYPE { get; set; }
        public string VALUE_DT { get; set; }
        public string CUSTOMER_ID { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string CUSTOMER_ADDRESS { get; set; }
        public string CUSTOMER_STATE { get; set; }
        public int CUSTOMER_PIN { get; set; }
        public string CUSTOMER_DOB { get; set; }
        public int LOAN_AMOUNT { get; set; }
        public string NOMINEE_NAME { get; set; }
        public string NOMINEE_RELATION { get; set; }
        public string NOMINEE_DOB { get; set; }
        public string NOMINEE_ADREE { get; set; }
        public string CUSTOMER_GENDER { get; set; }
        public string NOMINEE_GENDER { get; set; }
        public string CUSTOMER_SALUTATION { get; set; }
        public string NOMINEE_SALUTATION { get; set; }
        public int PERIOD { get; set; }
        public int INTEREST_RATE { get; set; }
        public int PINCODE { get; set; }
        public string STATECODE { get; set; }
        public string UTR { get; set; }
        public string DATE1 { get; set; }

    }
}
