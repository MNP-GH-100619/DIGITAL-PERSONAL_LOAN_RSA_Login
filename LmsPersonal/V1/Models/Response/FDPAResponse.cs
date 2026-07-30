using System;
using System.Collections.Generic;
using System.Text;

namespace LMSAPI.V1.Models.Response
{
    public class FDPAResponse
    {
        public string Status { get; set; }
        public string doc_id { get; set; }
        public string settl_transid { get; set; }
        public string responseMsg { get; set; }

    }
}
