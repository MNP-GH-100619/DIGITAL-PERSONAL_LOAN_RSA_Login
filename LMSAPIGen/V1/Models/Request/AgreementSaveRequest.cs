using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class AgreementSaveRequest
    {
          [JsonProperty("loanId")]
            //[Required(ErrorMessage = "loanId is required")]
            public string loanId { get; set; }

            [JsonProperty("documentId")]
            //[Required(ErrorMessage = "documentId is required")]
            public string documentId { get; set; }

            [JsonProperty("ip_address")]
          //  [Required(ErrorMessage = "ip_address is required")]
            public string ip_address { get; set; }

            [JsonProperty("agreementType")]
            // [Required(ErrorMessage = "documentId is required")]
            public string agreementType { get; set; }

    }

    public class getLanguageDetailsRequest
    {
        [JsonProperty("mobileNo")]
        //[Required(ErrorMessage = "mobileNo is required")]
        public string mobileNo { get; set; }
    }
    public class getLoanIdDetails
    {
        public int loanstatus { get; set; }
    }
    public class Agreement_Status_Request
    {
        public string loan_id { get; set; }
        public string doc_id { get; set; }
        public int status { get; set; }
    }
}
