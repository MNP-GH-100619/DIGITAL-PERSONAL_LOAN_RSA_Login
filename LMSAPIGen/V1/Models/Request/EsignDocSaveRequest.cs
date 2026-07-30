using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;


namespace LmsPersonal.V1.Models.Request
{
    public class EsignDocSaveRequest
    {
        [JsonProperty("loanId")]
       // [Required(ErrorMessage = "loanId is required")]
        public string  loanId{ get; set; }

        [JsonProperty("documentId")]
       // [Required(ErrorMessage = "documentId is required")]
        public string documentId { get; set; }

        [JsonProperty("Agreement")]
       // [Required(ErrorMessage = "Agreement is required")]
        public string Agreement { get; set; }



    }

    public class GetDocumentDetails
    {
        [JsonProperty("documentID")]
       // [Required(ErrorMessage = "documentID is required")]
        public string documentID { get; set; }
    }

    public class GetAllDocumentDetails
    {
        [JsonProperty("loanId")]
        //[Required(ErrorMessage = "loanId is required")]
        public string loanId { get; set; }
    }
}
