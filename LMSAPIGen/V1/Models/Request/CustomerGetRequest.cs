using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using static GlobalValues.GlobalVariables;
using static GlobalValues.CustomerValidationMessages;
using Newtonsoft.Json;
namespace LMSAPIGen.V1.Models.Request
{
   
    public class CustomerGetRequest
    {
        #region Declaration
      

        //[Required(ErrorMessage = "Login ID is required")]
        //[StringLength(15, ErrorMessage = Invalid.validName)]
        [JsonProperty("LoginID")]
        public string LOGIN_ID { get; set; }
      
        #endregion

    }
   
    public class getCollectionTypeRequest
    {
        [JsonProperty("toMonth")]
        public int toMonth { get; set; }
        [JsonProperty("rowCount")]
        public int rowCount { get; set; }
    }


    public class TypeRequest
    {
        public int typeID { get; set; }
    }
    public class settlementRequest
    {
        public string loan_id { get; set; }
        public string collection_date { get; set; }
        public string attachment { get; set; }

        public string user_id { get; set; }
        public string attachementName { get; set; }
        public string attachement_Ext { get; set; }
        public string attachement_type { get; set; }
        public float amount { get; set; }
        public string emp_name { get; set; }
    }
    public class settlementDocRequest
    {
        public string loan_id { get; set; }
    }
    public class settlementApprovalRequest
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
        public string User_id { get; set; }
        public int flag { get; set; }
        public decimal waiveramount { get; set; }
        [JsonProperty("AdditionalCharges")]
        public decimal AdditionalCharges { get; set; }
        [JsonProperty("PaymentDtls")]
        public string PAYMENT_DTLS { get; set; }
        [JsonProperty("CollectionAmt")]
        public decimal COLLECTION_AMT { get; set; }
        //[Required(ErrorMessage = "Customer ID is required")]
        //[StringLength(30, ErrorMessage = Invalid.validName)]
        [JsonProperty("CustID")]
        public string CUST_ID { get; set; }
        [JsonProperty("attachement")]
        public string attachement { get; set; }
    }
    public class settlementApprovalgetRequest
    {
        public string loan_id { get; set; }
        public string Product_id { get; set; }
        public string firm_id { get; set; }
        public string branch_id { get; set; }
    }
}
