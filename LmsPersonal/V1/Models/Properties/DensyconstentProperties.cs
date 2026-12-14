using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class DensyconstentProperties
    {

        public int id { get; set; }
        public string tittle { get; set; }
        
        public string tittle_content { get; set; }
        
        public int deny_allow_status { get; set; }
        
        //public string updated_date { get; set; }
        
        //public int Mail_Access { get; set; }
        
        //public int Contact_Access { get; set; }
    }
    public class DenyconstentTittleProperties
    {
        public int id { get; set; }

        public int deny_allow_status { get; set; }
    }
}
