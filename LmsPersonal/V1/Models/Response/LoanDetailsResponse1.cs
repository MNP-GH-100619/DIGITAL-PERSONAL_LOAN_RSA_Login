using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class LoanDetailsResponse1 : BaseResponse

    {
        public List<LoandataProperties1> loanDataList;
        public List<LoandetailsProperties1> loanDetailsList;
        public List<ForeclosurePropoerties> foreclosures;
        public List<InterestCertificateProperties> certificateProperties;

    }
}
