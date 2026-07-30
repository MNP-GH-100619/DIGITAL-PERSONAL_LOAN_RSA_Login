using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Models.Response
{
    public class AgreementSearchResponse : BaseResponse
    {
        public List<AgreementSearchProperties> DataList;
    }
    public class GetLoansForAgreementDownloadResponse : BaseResponse
    {
        public List<GetLoansForAgreementDownloadProperties> DataList;
    }
    public class GetAgreementDetailsResponse : BaseResponse
    {
        public string url { get; set; }
    }

}

