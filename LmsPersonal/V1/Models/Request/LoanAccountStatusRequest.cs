using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Request
{
    public class LoanAccountStatusRequest
    {
        public string loanId { get; set; }
        public string CustomerId { get; set; }
        public string customer_name { get; set; }
        public string deathDate { get; set; }
        public string deathCertificate { get; set; }
        public string legalCertificate { get; set; }
        public decimal loanAmount { get; set; }
        public decimal SettlementAmount { get; set; }
        public string RequestDate { get; set; }
        public string RequestedEmpCode { get; set; }
        public string NomineeName { get; set; }
        public string AccountStatus { get; set; }
        public int Status { get; set; }
    }
    public class ApprovalRequest
    {
        public string loanId { get; set; }
        public string AccountStatus { get; set; }
        public string APPROVEREMPCODE { get; set; }
        public string APPROVALDATE { get; set; }
        public int Status { get; set; }



    }
    public class GetRequestDataRequest
    {
        public string FromDATE { get; set; }
        public string TODate { get; set; }
       

    }
    public class GetDashBoardRequest
    {
        public string FromDATE { get; set; }
        public string TODate { get; set; }


    }
}
