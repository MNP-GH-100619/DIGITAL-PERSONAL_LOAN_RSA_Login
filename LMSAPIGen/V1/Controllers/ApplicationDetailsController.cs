using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Swagger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    //[TokenValidator]
    [Produces("application/json")]
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ApplicationDetailsController : ControllerBase
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        [HttpPost]
        public ActionResult<ApplicationidResponse> Post([FromBody] ApplicationidRequest Request)
        {
            if (ModelState.IsValid)
            {
                string customer_id = generalUtility.DecryptPassword(Request.customer_id);
                string RATE_OF_INTEREST = generalUtility.DecryptPassword(Request.RATE_OF_INTEREST);
                string TENURE = generalUtility.DecryptPassword(Request.TENURE);
                string LOAN_AMOUNT = generalUtility.DecryptPassword(Request.LOAN_AMOUNT);
                string CUSTOMER_NAME = generalUtility.DecryptPassword(Request.CUSTOMER_NAME);
                string INSURANCE_AMOUNT = generalUtility.DecryptPassword(Request.INSURANCE_AMOUNT);
                string SCHEME_ID = generalUtility.DecryptPassword(Request.SCHEME_ID);
                string EMI_AMOUNT = generalUtility.DecryptPassword(Request.EMI_AMOUNT);
                string GST = generalUtility.DecryptPassword(Request.GST);
                string TOTAL_INTEREST = generalUtility.DecryptPassword(Request.TOTAL_INTEREST);
                string TOTAL_PAYABLE = generalUtility.DecryptPassword(Request.TOTAL_PAYABLE);
                string PROCESSING_FEE = generalUtility.DecryptPassword(Request.PROCESSING_FEE);
                string NET_RECEIVABLE = generalUtility.DecryptPassword(Request.NET_RECEIVABLE);
                string REMARKS = generalUtility.DecryptPassword(Request.REMARKS);
                string Transfered_LoanAmt = generalUtility.DecryptPassword(Request.Transfered_LoanAmt);
                //string str = Request.inputdata;
                ApplicationidRequest mreq= new ApplicationidRequest();
                mreq.customer_id = customer_id;
                mreq.RATE_OF_INTEREST = RATE_OF_INTEREST;
                mreq.TENURE = TENURE;
                mreq.LOAN_AMOUNT = LOAN_AMOUNT;
                mreq.CUSTOMER_NAME = CUSTOMER_NAME;
                mreq.INSURANCE_AMOUNT = INSURANCE_AMOUNT;
                mreq.SCHEME_ID = SCHEME_ID;
                mreq.EMI_AMOUNT=EMI_AMOUNT;
                mreq.GST = GST;
                mreq.TOTAL_INTEREST = TOTAL_INTEREST;
                mreq.TOTAL_PAYABLE = TOTAL_PAYABLE;
                mreq.PROCESSING_FEE = PROCESSING_FEE;
                mreq.NET_RECEIVABLE=NET_RECEIVABLE;
                mreq.REMARKS = REMARKS;
                mreq.Transfered_LoanAmt = Transfered_LoanAmt;
                string Uri = appConfiguration.BaseUrlGen + "v1/ApplicationDetails";
                ApplicationidResponse response = generalUtility.InvokePostHttpClient<ApplicationidResponse, ApplicationidRequest>(mreq, Uri);

                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("customerDetails")]
        public ActionResult<DtlResponse> CustomerDetailsUpload([FromBody] CustomerDtlRequest Request)
        {
            if (ModelState.IsValid)
            {
                string APPLICATION_ID =generalUtility.DecryptPassword(Request.APPLICATION_ID);
        string NAME =generalUtility.DecryptPassword(Request.NAME);
        string FATHER_NAME =generalUtility.DecryptPassword(Request.FATHER_NAME);
        string MOTHER_NAME =generalUtility.DecryptPassword(Request.MOTHER_NAME);
        string DOB =generalUtility.DecryptPassword(Request.DOB);
        string GENDER =generalUtility.DecryptPassword(Request.GENDER);
        string ADDRESS =generalUtility.DecryptPassword(Request.ADDRESS);
         string PINCODE =generalUtility.DecryptPassword(Request.PINCODE);
        string LANDMARK =generalUtility.DecryptPassword(Request.LANDMARK);
        string HOME_DISTANCE =generalUtility.DecryptPassword(Request.HOME_DISTANCE);
        string JOB_TITLE =generalUtility.DecryptPassword(Request.JOB_TITLE);
        string OFFICE_ADDRESS =generalUtility.DecryptPassword(Request.OFFICE_ADDRESS);
        string OFFICE_CONTACT_NUMBER =generalUtility.DecryptPassword(Request.OFFICE_CONTACT_NUMBER);
         string OFFICE_PINCODE =generalUtility.DecryptPassword(Request.OFFICE_PINCODE);
        string MONTHLY_INCOME =generalUtility.DecryptPassword(Request.MONTHLY_INCOME);
        string MONTHLY_FAMILY_INCOME =generalUtility.DecryptPassword(Request.MONTHLY_FAMILY_INCOME);
        string HOME_CATEGORY =generalUtility.DecryptPassword(Request.HOME_CATEGORY);
        string EMAIL =generalUtility.DecryptPassword(Request.EMAIL);
        string EMPLOYMENT_CATEGORY =generalUtility.DecryptPassword(Request.EMPLOYMENT_CATEGORY);
        string employment_Sector =generalUtility.DecryptPassword(Request.employment_Sector);
        string office_name =generalUtility.DecryptPassword(Request.office_name);
         string add_contact_no =generalUtility.DecryptPassword(Request.add_contact_no);
         string cut_whatsapp_no =generalUtility.DecryptPassword(Request.cut_whatsapp_no);
        string vehicle_type =generalUtility.DecryptPassword(Request.vehicle_type);
        string vehicle_registration_no =generalUtility.DecryptPassword(Request.vehicle_registration_no);
        string loan_purpose =generalUtility.DecryptPassword(Request.loan_purpose);
        string remark =generalUtility.DecryptPassword(Request.remark);


                CustomerDtlRequest1 mreq = new CustomerDtlRequest1();

                mreq.APPLICATION_ID = APPLICATION_ID;
                mreq.NAME = NAME;
                mreq.EMAIL = EMAIL;
                mreq.FATHER_NAME = FATHER_NAME;
                mreq.MOTHER_NAME = MOTHER_NAME;
                mreq.GENDER = GENDER;
                mreq.DOB = DOB;
                mreq.HOME_CATEGORY = HOME_CATEGORY;
                mreq.MONTHLY_INCOME = MONTHLY_INCOME;
                mreq.loan_purpose = loan_purpose;
                mreq.remark = remark;
                mreq.ADDRESS = ADDRESS;
                mreq.add_contact_no = add_contact_no;
                mreq.EMPLOYMENT_CATEGORY = EMPLOYMENT_CATEGORY;
                mreq.employment_Sector = employment_Sector;
                mreq.cut_whatsapp_no = cut_whatsapp_no;
                mreq.HOME_DISTANCE = HOME_DISTANCE;
                mreq.PINCODE = int.Parse(PINCODE);
                mreq.OFFICE_PINCODE = int.Parse(OFFICE_PINCODE);
                mreq.OFFICE_ADDRESS = OFFICE_ADDRESS;
                mreq.vehicle_registration_no = vehicle_registration_no;
                mreq.vehicle_type = vehicle_type;
                mreq.JOB_TITLE = JOB_TITLE;


                string Uri = appConfiguration.BaseUrlGen + "v1/ApplicationDetails/customerDetails";
                DtlResponse response = generalUtility.InvokePostHttpClient<DtlResponse, CustomerDtlRequest1>(mreq, Uri);
                //EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("NomineeDetails")]
        public ActionResult<DtlResponse> NomineeDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ApplicationDetails/NomineeDetails";
                //DtlResponse response = generalUtility.InvokePostHttpClient<DtlResponse, NomineeRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("QuestionDetails")]
        public ActionResult<DtlResponse> QuestionDetails([FromBody]EncryptedRequest Request)
        {
            if (ModelState.IsValid)
            {
                string str = Request.inputdata;
                string Uri = appConfiguration.BaseUrlGen + "v1/ApplicationDetails/QuestionDetails";
                // DtlResponse response = generalUtility.InvokePostHttpClient<DtlResponse, QuestionRequest>(request, Uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        //[HttpPost("FetchingTenure")]
        //public ActionResult<FetchTenureResponce>FetchTenure([FromBody]FetchTenureRequest request)
        //{
        //    if(ModelState.IsValid)
        //    {
        //        string uri = appConfiguration.BaseUrlGen + "v1/ApplicationDetails/FetchingTenure";
        //        FetchTenureResponce response = generalUtility.InvokePostHttpClient<FetchTenureResponce, FetchTenureRequest>(request, uri);
        //        return Ok(response);


        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("FetchInterestrate")]
        public ActionResult<FetchInterestRateResponce>FetchInterestRate([FromBody]EncryptedRequest Request)

        {
            if(ModelState.IsValid)
            {
                string str = Request.inputdata;
                string uri =appConfiguration.BaseUrlGen + "v1/ApplicationDetails/FetchInterestrate";
                //FetchInterestRateResponce responce = generalUtility.InvokePostHttpClient<FetchInterestRateResponce, FetchInterestRateResquest>(request, uri);
                EncryptedResponse response = generalUtility.InvokePostHttp(str, uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
                   

           
        }

        [HttpPost("CustMobileNO")]
        public ActionResult<CustMobileResponse> FetchInterestRatee([FromBody] CustMobileRequest Request)
        {
            if (ModelState.IsValid)
            {
                //string str = Request.inputdata;
                string Mobile_No = generalUtility.DecryptPassword(Request.Mobile_No);
                 string cust_id = generalUtility.DecryptPassword(Request.cust_id);
                CustMobileRequest mobileRequest = new CustMobileRequest();
                mobileRequest.Mobile_No = Mobile_No;
                mobileRequest.cust_id = cust_id;
                string uri = appConfiguration.BaseUrlGen + "v1/ApplicationDetails/CustMobileNO";
                CustMobileResponse response = generalUtility.InvokePostHttpClient<CustMobileResponse, CustMobileRequest>(mobileRequest, uri);
                string json = JsonConvert.SerializeObject(response);
                string encrypted = generalUtility.EncryptPassword(json);

                var encryptedResponse = new EncryptedResponse
                {
                    message = "Success",
                    EncryptedData = encrypted
                };

                return Ok(encryptedResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }



        }




    }
}