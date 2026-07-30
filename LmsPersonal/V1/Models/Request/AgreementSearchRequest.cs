using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class AgreementSearchRequest
    {
        [Required(ErrorMessage = "Search value is required")]
        [JsonProperty("SearchValue")]
        public int SEARCH_VALUE { get; set; }
        [Required(ErrorMessage = "Search type is required")]
        [JsonProperty("SearchType")]
        public string SEARCH_TYPE { get; set; }
        [Required(ErrorMessage = "Search data is required")]
        [JsonProperty("SearchData")]
        public string SEARCH_DATA { get; set; }
        [JsonProperty("flag")]
        public int flag { get; set; }
    }
    public class GetLoansForAgreementDownloadRequest
    {
        [JsonProperty("FromDate")]
        public string FromDate { get; set; }
        [JsonProperty("ToDate")]
        public string ToDate { get; set; }
    }
    public class GetDetailsForAgreementDownloadRequest
    {
        [JsonProperty("loanid")]
        public string loanid { get; set; }
      
    }
    public class GetAgreementDetailsRequest
    {
        public string Loanid { get; set; }
    }
}
