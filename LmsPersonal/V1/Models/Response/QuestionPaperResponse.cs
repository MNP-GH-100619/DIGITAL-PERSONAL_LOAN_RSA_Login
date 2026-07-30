using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Properties;


namespace LmsPersonal.V1.Models.Response
{
   
    public class QuestionPaperResponse : BaseResponse
    {
        public List<QuestionPaperProperties> questionPaperList { get; set; }
    }
}
