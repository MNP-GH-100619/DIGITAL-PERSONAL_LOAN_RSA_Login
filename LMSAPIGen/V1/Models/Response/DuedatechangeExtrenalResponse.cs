using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Models.Response
{
    public class DuedatechangeExtrenalResponse
    {
        public class AttachedEstampDetails
        {
        }

        public class OtherDocDetails
        {
        }

        public class TemplatesResponse
        {
            public string id { get; set; }
            public bool is_agreement { get; set; }
            public string agreement_type { get; set; }
            public string agreement_status { get; set; }
            public string file_name { get; set; }
            public string created_at { get; set; }
            public bool self_signed { get; set; }
            public string self_sign_type { get; set; }
            public int no_of_pages { get; set; }
            public List<SigningParty> signing_parties { get; set; }
            public SignRequestDetails sign_request_details { get; set; }
            public string channel { get; set; }
            public OtherDocDetails other_doc_details { get; set; }
            public AttachedEstampDetails attached_estamp_details { get; set; }
        }

        public class SigningParty
        {
            public string name { get; set; }
            public string status { get; set; }
            public string type { get; set; }
            public string signature_type { get; set; }
            public string identifier { get; set; }
            public string reason { get; set; }
            public string expire_on { get; set; }
        }

        public class SignRequestDetails
        {
            public string name { get; set; }
            public string requested_on { get; set; }
            public string expire_on { get; set; }
            public string identifier { get; set; }
            public string requester_type { get; set; }
        }
        public class GetTemplatesResponse
        {
            public string id { get; set; }
            public bool is_agreement { get; set; }
            public string agreement_type { get; set; }
            public string agreement_status { get; set; }
            public string file_name { get; set; }
            public string updated_at { get; set; }
            public string created_at { get; set; }
            public bool self_signed { get; set; }
            public string self_sign_type { get; set; }
            public int no_of_pages { get; set; }
            public List<SigningParty1> signing_parties { get; set; }
            public SignRequestDetails1 sign_request_details { get; set; }
            public string channel { get; set; }
            public OtherDocDetails1 other_doc_details { get; set; }
            public AttachedEstampDetails1 attached_estamp_details { get; set; }
        }
        public class SigningParty1
        {
            public string name { get; set; }
            public string status { get; set; }
            public string updated_at { get; set; }
            public string type { get; set; }
            public string signature_type { get; set; }
            public string identifier { get; set; }
            public string reason { get; set; }
            public string expire_on { get; set; }
        }

        public class SignRequestDetails1
        {
            public string name { get; set; }
            public string requested_on { get; set; }
            public string expire_on { get; set; }
            public string identifier { get; set; }
            public string requester_type { get; set; }
        }
        public class AttachedEstampDetails1
        {
        }

        public class OtherDocDetails1
        {
        }


    }


}

