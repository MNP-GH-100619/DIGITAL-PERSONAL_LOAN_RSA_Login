using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class SaarthiAPIResponse
    {

    }
    public class PushtoSystemResponse
    {
        public string message { get; set; }
        public string requestId { get; set; }
    }
    public class SaarthiApiResponse
    {
        public Data1 data { get; set; }
        
    }
    public class Data1
    {
        public Data2 data { get; set; }
        
    }
    public class Data2
    {
        public bool success { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }
        public int valid_for { get; set; }
    }
        public class RefreshTokenResponse
    {
        public RData data { get; set; }
       
    }
    public class RData
    {
        public RefreshData data { get; set; }

    }
    public class RefreshData
    {
        public string access_token { get; set; }
        public bool success { get; set; }
    }

    public class GetStatusResponse
    {
        public IList<Data> data { get; set; }
    }
    public class FailureReason
    {
        public string loanId { get; set; }
        public string reason { get; set; }

    }
    public class Data
    {
        public string requestId { get; set; }
        public int failedToInsert { get; set; }
        public int successfullyInserted { get; set; }
        public int dataReceived { get; set; }
        public string status { get; set; }
        public string id { get; set; }
        public IList<FailureReason> failureReason { get; set; }

    }
   
}
