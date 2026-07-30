using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Request
{
    public class AgreementDataRequest
    {
        //[Required(ErrorMessage = "Firm id is required")]
        //[Range(0, 999, ErrorMessage = "Please use a valid firm id")]
        public int FirmId { get; set; }

        //[Required(ErrorMessage = "CustomerID is required")]
        //[RegularExpression("^[0-9]+$", ErrorMessage = "Please use a valid CustomerID")]
        public string CustomerID { get; set; }
    }
}
