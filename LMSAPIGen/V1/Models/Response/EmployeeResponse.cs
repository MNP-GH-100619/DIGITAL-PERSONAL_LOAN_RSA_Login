using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LMSAPIGen.V1.Models.Response
{
    public class EmployeeResponse : BaseResponse
    {
        public EmployeeResponse() { }

        public int count { get; set; }
        public List<EmployeeProperties> employeeList { get; set; }       
    }

    public class EmployeeBranchResponse : BaseResponse
    {
     

        public string  branchID { get; set; }
       
    }
}
