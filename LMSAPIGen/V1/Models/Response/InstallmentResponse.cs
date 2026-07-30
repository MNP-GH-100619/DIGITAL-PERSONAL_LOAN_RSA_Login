using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Properties;
using APIBaseClassLibrary.V1.Models.Response;
using Newtonsoft.Json;
using LMSAPIGen.V1.Models.Properties;

namespace LMSAPIGen.V1.Models.Response
{
    public class InstallmentResponse : BaseResponse
    {
        public List<InstallmentProperty> instaProperties { get; set; }
    }

    //-----------------------ach create debit---------------------------------------------------
    public class ACHDebitResponse : BaseResponse
    {
        public string id { get; set; }
        [JsonProperty("object")]
        public string _object { get; set; }
        public int amount { get; set; }
        public string charge_date { get; set; }
        public int created { get; set; }
        public string customer { get; set; }
        public object failure_code { get; set; }
        public object failure_message { get; set; }
        public bool livemode { get; set; }
        public MetadataACHDebit metadata { get; set; }
        public string mandate { get; set; }
        public string nach_sponsor_bank { get; set; }
        public string nach_utility_code { get; set; }
        public string sequence_number { get; set; }
        public string status1 { get; set; }
        public string umrn { get; set; }
    }
    public class MetadataACHDebit
    {
    }

    //----------------------------------get payment mode------------------------------------

    public class PaymentModeResponses : BaseResponse
    {
        public List<PaymentModeProperties> paymentModeList;
        public List<CommonMasterProperty> statusList { get; set; }
        public List<AccountSearchProperties> accountNoList { get; set; }
    }

    public class CommonMasterReponses : BaseResponse
    {
        public List<CommonMasterProperty> commonDataList { get; set; }
    }
    public class AccountSearchResponses : BaseResponse
    {
        public List<AccountSearchProperties> accountList;
    }

    //--------------------------------------------------AddInstCollection----------------------------------
    public class CollectionResponse :BaseResponse
    {
        public string outputMessage { get; set; }
    }


    //--------------------------------get loan data-------------------------------------
    public class InstCollectionResponses : BaseResponse
    {

        public List<InstallmentPendingProperty> instPendingList { get; set; }
        public List<PendingCollectionProperty> pendingCollList { get; set; }
        public List<PendingChargeProperty> pendingChgList { get; set; }
        public List<LoanOutstandingProperty> outstandingData { get; set; }
        public List<PaymentModeProperty> paymentModeList { get; set; }
        public List<LoanSearchProperty> loanDataList { get; set; }
        public string outputMessage { get; set; }
        public int outputFlag { get; set; }
    }
    public class LoanSearchResponses : BaseResponse
    {
        public List<LoanSearchProperty> loanDataList;

    }
    public class SubAccountSearchResponses : BaseResponse
    {
        public List<SubAccountSearchProperty> accountList;
    }

    //-------------------------------------------instrument realisation----------------------------------------
    public class InstrumentRealisationResponses : BaseResponse
    {
        public List<PendingClearanceProperty> pendingClearanceList { get; set; }
        public string outputMessage { get; set; }
    }
    public class GetMandateIDResponse : BaseResponse
    {
        public List<GetMandateIDProperties> mandateList { get; set; }
    }
}
