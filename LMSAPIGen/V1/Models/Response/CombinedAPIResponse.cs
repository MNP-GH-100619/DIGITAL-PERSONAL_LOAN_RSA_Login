using APIBaseClassLibrary.V1.Models.Response;
using LmsPersonal.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class CombinedAPIResponse : BaseResponse
    {
        public InstCollectionResponse instResponse { get; set; }

        public AgreementSaveResponse agreementSaveResponse { get; set; }

        public InsurancePostResponse insurancePostResponse { get; set; }

        public string OutputMessage { get; set; }
    }
    public class MandatePostResponseConsole
    {
        public MandatePostResponse data { get; set; }
    }
    public class MandatePostResponse
    {
        public string id { get; set; }
        [JsonProperty("object")]
        public string _object { get; set; }
        public int created { get; set; }
        public bool livemode { get; set; }
        public Metadatares metadata { get; set; }
        public string client_secret { get; set; }
        public string flow { get; set; }


        public NachDebitres nach_debit { get; set; }
        //  public Ownerres owner { get; set; }
        public string origin { get; set; }
        public Redirectres redirect { get; set; }
        public string type { get; set; }
        public string status { get; set; }
        public string agent { get; set; }
        public string bank_account { get; set; }
        public string customer { get; set; }
        public string mandate { get; set; }

    }
    public class Metadatares
    {
    }
    public class NachDebitres
    {

        public string amount_collection { get; set; }
        public string amount_maximum { get; set; }
        public string category_code { get; set; }
        public string category_description { get; set; }
        public string creditor_agent_code { get; set; }
        public string creditor_agent_mmbid { get; set; }
        public string creditor_agent_name { get; set; }
        public string creditor_name { get; set; }
        public string creditor_utility_code { get; set; }
        public string date_final_collection { get; set; }
        public string date_first_collection { get; set; }
        public string debtor_account_name { get; set; }
        public string debtor_account_number { get; set; }
        public string debtor_account_type { get; set; }
        public string debtor_agent_code { get; set; }
        public string debtor_agent_name { get; set; }
        public string debtor_agent_mmbid { get; set; }
        public string debtor_email { get; set; }
        public string debtor_mobile { get; set; }
        public string debtor_pan { get; set; }
        public string debtor_phone { get; set; }
        public string frequency { get; set; }
        public string instrument { get; set; }
        public string occurrence_sequence_type { get; set; }
        public string reference1 { get; set; }
        public string reference2 { get; set; }
        public string variant { get; set; }


    }
    public class Redirectres
    {
        //public string url { get; set; }
        //public string shortened_url { get; set; }
        public string url { get; set; }
        public string auth_mode { get; set; }
        public string return_url { get; set; }
        public string short_url { get; set; }


    }
    public class eNachDataResponse
    {

    }
    public class SMSApiResponse
    {
        public string status { get; set; }
        public string responsemsg { get; set; }
        //public IList<SMSResponseData> responseData { get; set; }
    }
}
