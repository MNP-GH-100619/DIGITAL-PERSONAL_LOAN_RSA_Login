using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class CustomerPhotoRequest
    {
        public string Attachment { get; set; }
        public string CustId { get; set; }
    }
}
