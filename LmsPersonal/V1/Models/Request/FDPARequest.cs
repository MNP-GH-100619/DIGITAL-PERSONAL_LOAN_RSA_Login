using System;
using System.Collections.Generic;
using System.Text;

namespace LMSAPI.V1.Models.Request
{
    public class FDPARequest
    {
        //public string brid { get; set; }
        //public string fmid { get; set; }
        public string custid { get; set; }
        public string ifsc { get; set; }
        public string accno { get; set; }
        public string rec_acc_typ { get; set; }
        public string custname { get; set; }
      //  public string branch_name { get; set; }
        public string mobile_no { get; set; }
        public string module_id { get; set; }
        public string doc_id { get; set; }
        public string amount { get; set; }
        public string settl_transid { get; set; }
        public string typestatus { get; set; }
        public string sftp { get; set; }
        public string valuedt { get; set; }
        public string userid { get; set; }
        public string gst_state_id { get; set; }

    }
}


