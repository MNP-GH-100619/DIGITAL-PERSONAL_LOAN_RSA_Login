using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace LmsPersonal.V1.Models.Properties
{
    public class QuestionPaperProperties
    {
        [JsonProperty("question_id")]
        public int question_id { get; set; }
        [JsonProperty("question")]
        public string question { get; set; }
      
    }
}
