using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class DueDateChangeGapDaysResponse :BaseResponse
    {
        public string outputMessage { get; set; }
        public decimal Gap_Days_Interest { get; set; }
        public decimal Gap_Days { get; set; }
        public DateTime Next_Due_Date { get; set; }
    }
}
