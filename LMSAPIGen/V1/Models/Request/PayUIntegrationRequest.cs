using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LMSAPIGen.V1.Models.Request
{
    public class PayUIntegrationRequest
    {
    }

    public class PayUTransactionRequest
    {
        public string key { get; set; }
        public string txnid { get; set; }
        public string amount { get; set; }
        public string productinfo { get; set; }
        public string firstname { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string surl { get; set; }
        public string furl { get; set; }
        public string hash { get; set; }
    }
   public class PayUPaymentStatusVerificationRequest
    {
        public string key { get; set; }
        public string command { get; set; }
        public string var1 { get; set; }
        public string hash { get; set; }
       
    }
}
