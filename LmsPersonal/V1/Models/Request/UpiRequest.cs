using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class UpiRequest
    {

        public string requestId { get; set; }
        public string service { get; set; }
        public string encryptedKey { get; set; }
        public string oaepHashingAlgorithm { get; set; }
        public string iv { get; set; }
        public string encryptedData { get; set; }
        public string clientInfo { get; set; }
        public string optionalParam { get; set; }
    }
}
