using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class DueDateChangeResponse :BaseResponse
    {
        public string outputMessage { get; set; }

        public int EMI_DAY { get; set; }

    }
}
