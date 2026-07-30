using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.BLL
{
    public class CombinedAPIManager
    {
        public CombinedAPIResponse CombinedAPI()
        {
            DBAccessHelper helper = new DBAccessHelper();
            CombinedAPIResponse response = new CombinedAPIResponse();
            ApiManager apiManager = new ApiManager();
            eNachDataRequest _enachRegistrationRequest = new eNachDataRequest();




            DataTable dt = new DataTable();
            string query = "select * from enachconsole where statusid=0";
            dt = helper.ExecuteDataSet(query).Tables[0];

            string Url2 = "https://unsecurepl.manappuram.com/tw/eNach_Public/api/v1/eNach/NewCustPayment";
            string Url3 = "https://unsecurepl.manappuram.com/tw/enach_api_public/api/eNach/NachRegistration";

            newCustPaymentRequest _newCustPaymentRequest = new newCustPaymentRequest();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                enachDebitRequest newCust = new enachDebitRequest();

                newCust.debtor_account_name = dt.Rows[i]["debtor_account_name"].ToString();
                newCust.debtor_agent_code = dt.Rows[i]["debtor_agent_code"].ToString();
                newCust.debtor_account_number = dt.Rows[i]["debtor_account_number"].ToString();
                newCust.date_first_collection = Convert.ToDateTime(dt.Rows[i]["date_first_collection"]).ToString("yyyy-MM-dd");
                newCust.frequency = dt.Rows[i]["frequency"].ToString();
                newCust.amount_maximum = dt.Rows[i]["amount_maximum"].ToString();
                newCust.debtor_account_type = dt.Rows[i]["debtor_account_type"].ToString();
                newCust.reference1 = dt.Rows[i]["reference1"].ToString();
                newCust.date_final_collection = Convert.ToDateTime(dt.Rows[i]["date_final_collection"]).ToString("yyyy-MM-dd");
                newCust.creditor_agent_code = dt.Rows[i]["creditor_agent_code"].ToString();
                newCust.creditor_utility_code = dt.Rows[i]["creditor_utility_code"].ToString();
                newCust.category_code = dt.Rows[i]["category_code"].ToString();
                newCust.debtor_email = dt.Rows[i]["debtor_email"].ToString();
                newCust.debtor_mobile = dt.Rows[i]["debtor_mobile"].ToString();

                _newCustPaymentRequest.type = dt.Rows[i]["type"].ToString();

                newCust.amount_collection = "";

                _newCustPaymentRequest.nach_debit = newCust;

                MandatePostResponseConsole res = new ApiManager().InvokePostHttpClients<MandatePostResponseConsole, newCustPaymentRequest>(_newCustPaymentRequest, Url2);

                if (res.data != null)
                {
                    _enachRegistrationRequest.AccountType = 1;
                    _enachRegistrationRequest.ApplicationId = Convert.ToInt32(dt.Rows[i]["ApplicationId"].ToString());
                    _enachRegistrationRequest.bankAccNo = dt.Rows[i]["debtor_account_number"].ToString();
                    _enachRegistrationRequest.BankCode = dt.Rows[i]["debtor_agent_code"].ToString();
                    _enachRegistrationRequest.BankId = "";
                    if (dt.Rows[i]["amount_collection"].ToString() != "")
                    {
                        _enachRegistrationRequest.CollectionAmt = Convert.ToDecimal(dt.Rows[i]["amount_collection"].ToString());
                    }
                    else
                    {
                        _enachRegistrationRequest.CollectionAmt = 0;
                    }
                    _enachRegistrationRequest.ContactNo = dt.Rows[i]["debtor_mobile"].ToString();
                    _enachRegistrationRequest.CustomerId = dt.Rows[i]["reference1"].ToString();
                    _enachRegistrationRequest.CustomerName = dt.Rows[i]["debtor_account_name"].ToString();
                    _enachRegistrationRequest.EmailId = dt.Rows[i]["debtor_email"].ToString();
                    _enachRegistrationRequest.Finaldate = Convert.ToDateTime(dt.Rows[i]["date_final_collection"]).ToString("yyyy-MM-dd");
                    _enachRegistrationRequest.FirstDate = Convert.ToDateTime(dt.Rows[i]["date_first_collection"]).ToString("yyyy-MM-dd");
                    _enachRegistrationRequest.Frequency = dt.Rows[i]["frequency"].ToString();
                    _enachRegistrationRequest.IFSC = "";
                    _enachRegistrationRequest.LoanNo = dt.Rows[i]["LoanNo"].ToString();
                    _enachRegistrationRequest.MandateCode = res.data.id;
                    _enachRegistrationRequest.MandateId = res.data.id;
                    _enachRegistrationRequest.MandateType = 1;
                    _enachRegistrationRequest.MaximumAmt = Convert.ToDecimal(dt.Rows[i]["amount_maximum"].ToString());
                    _enachRegistrationRequest.mbankId = "";
                    _enachRegistrationRequest.McustId = "";
                    _enachRegistrationRequest.ProductId = 0;
                    _enachRegistrationRequest.RegisterBy = "";


                    if (dt.Rows[i]["amount_collection"].ToString() != "")
                    {
                        _enachRegistrationRequest.CollectionAmt = Convert.ToDecimal(dt.Rows[i]["amount_collection"].ToString());
                    }
                    else
                    {
                        _enachRegistrationRequest.CollectionAmt = 0;
                    }


                    eNachDataResponse regRes = new ApiManager().InvokePostHttpClients<eNachDataResponse, eNachDataRequest>(_enachRegistrationRequest, Url3);

                    string msg;

                    SmsRequest smsRequest = new SmsRequest()
                    {
                        message = "To process mandate request for Ref No. " + dt.Rows[i]["reference1"].ToString() + " please complete the nach formality with MANAPPURAM FINANCE LIMITED using " + res.data.redirect.url,
                        receipientNo = dt.Rows[i]["debtor_mobile"].ToString(),
                        //receipientNo = "9400590902",
                        //clientID = dt.Rows[i]["debtor_agent_code"].ToString(),
                        clientID = "1",
                        messageType = 1
                    };


                    msg = "To process mandate request for Ref No. " + dt.Rows[i]["reference1"].ToString() + " please complete the nach formality with MANAPPURAM FINANCE LIMITED using " + res.data.redirect.url;
                    SMSApiResponse sMSApiResponse = new ApiManager().InvokePostHttpClientsss<SMSApiResponse, SmsRequest>(smsRequest, "http://mac.mactech.net.in/smsapi/api/v1/sendmessage").Item1;
                    string smsOutput = string.Empty;
                    SmsRequest req = new SmsRequest();
                    if (sMSApiResponse.status == "Success")
                    {
                        smsOutput = JsonConvert.SerializeObject(sMSApiResponse);
                        string qry = "insert into sms_log_details values('" + dt.Rows[i]["debtor_mobile"].ToString() + "','" + msg + "',sysdate)";
                        int val = helper.ExecuteNonQuery(qry);

                        string qry_url = "insert into enach_url values ('" + dt.Rows[i]["ApplicationId"].ToString() + "','" + res.data.redirect.url + "')";
                        int value = helper.ExecuteNonQuery(qry_url);
                    }

                    else
                    {
                        response.OutputMessage = "Otp sending failed due to Bad gateway";
                    }
                    string qry_update = "update enachconsole set statusid=1 where LoanNo = '" + dt.Rows[i]["LoanNo"].ToString() + "'";
                    int j = helper.ExecuteNonQuery(qry_update);
                }


            }
            return response;
        }
    }
}
