using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Properties
{
    public class LoanAccountStatusPropertes
    {
        public string loanId { get; set; }
        public string CustomerId { get; set; }
        public string customer_name { get; set; }
        public string deathDate { get; set; }
        public byte[] deathCertificate { get; set; }
        public byte[] legalCertificate { get; set; }
        public decimal loanAmount { get; set; }
        public decimal SettlementAmount { get; set; }
        public string RequestDate { get; set; }
        public string RequestedEmpCode { get; set; }
        public string NomineeName { get; set; }
        public string AccountStatus { get; set; }
       
    }
    public class DashBoardPropertes
    {
        public string loanId { get; set; }
        public string CustomerId { get; set; }
        public string customer_name { get; set; }
        public string deathDate { get; set; }
        public byte[] deathCertificate { get; set; }
        public byte[] legalCertificate { get; set; }
        public decimal loanAmount { get; set; }
        public decimal SettlementAmount { get; set; }
        public string RequestDate { get; set; }
        public string RequestedEmpCode { get; set; }
        public string NomineeName { get; set; }
        public string AccountStatus { get; set; }
        public string APPROVEREMPCODE { get; set; }
        public string APPROVALDATE { get; set; }
        public string STATUS { get; set; }

    }
}
