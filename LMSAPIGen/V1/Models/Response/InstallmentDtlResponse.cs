using APIBaseClassLibrary.V1.Models.Response;
using LMSAPIGen.V1.Models.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class InstallmentDtlResponse
    {
        public List<InstallmentDtlProperties> instDetailsList;

    }
    public class SettlementResponse : BaseResponse
    {
        public string Message { get; set; }

    }
    public class settlemnetDocResponse : BaseResponse
    {
        public List<settlementProperties> SettlementList;



    }
    public class CollectionApprovalResponse : BaseResponse
    {
        public string outputMessage { get; set; }


    }
    public class CollectionGetApprovalResponse : BaseResponse
    {
        public string outputMessage { get; set; }
        public List<SettlementtDtlProperties> SettlementList;
        public List<WaiverBifuricationProperties> loanDataList;
        public List<loansettleadditionalchargeProperties> loanChargeList;
    }

}
