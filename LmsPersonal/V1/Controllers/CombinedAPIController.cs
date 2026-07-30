using LMSAPI.V1.BLL;
using LMSAPI.V1.Models.Request;
using LMSAPI.V1.Models.Response;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/CombinedAPI")]
    public class CombinedAPIController : Controller
    {
        [HttpPost]
        public ActionResult<CombinedAPIResponse> Post([FromBody]CombinedAPIRequest request)
        {
            if (ModelState.IsValid)
            {
                CombinedAPIResponse response = new CombinedAPIResponse();

                LoanConfirmationRequest loanConfRequest = new LoanConfirmationRequest();
                loanConfRequest.CUST_ID = request.CUST_ID;
                loanConfRequest.INTEREST_RATE = request.INTEREST_RATE;
                loanConfRequest.LOAN_AMOUNT = request.LOAN_AMOUNT;
                loanConfRequest.PAYMENT_DTL = request.PAYMENT_DTL;
                loanConfRequest.SCHEME_DTLS = request.SCHEME_DTLS;
                loanConfRequest.SCHEME_ID = request.SCHEME_ID;
                loanConfRequest.TYPE_ID = request.TYPE_ID;

                InstCollectionResponse instCollectionResponse = new InstCollectionResponse();
                InstCollectionManager instCollectionManager = new InstCollectionManager();

                instCollectionResponse=instCollectionManager.AddLoanConfirmation(loanConfRequest);

                //---------------------------------------------------------------------------------------------------------------

                AgreementSaveRequest agreementSaveRequest = new AgreementSaveRequest();
                agreementSaveRequest.agreementType = request.agreementType;
                agreementSaveRequest.documentId = request.documentId;
                agreementSaveRequest.ip_address = request.ip_address;
                agreementSaveRequest.loanId = request.loanId;

                AgreementSaveResponse agreementSaveResponse = new AgreementSaveResponse();
                AgreementSaveManager agreementSavemanager = new AgreementSaveManager();
                agreementSaveResponse=agreementSavemanager.SaveAgreement(agreementSaveRequest);

                //-----------------------------------------------------------------------------------------------------------------

                InsuranceRequest insuranceRequest = new InsuranceRequest();
                insuranceRequest.Address = request.Address;
                insuranceRequest.Applicationid = request.Applicationid;
                insuranceRequest.CompanyName = request.CompanyName;
                insuranceRequest.CUSTOMERDOB = request.CUSTOMERDOB;
                insuranceRequest.CUSTOMERID = request.CUSTOMERID;
                insuranceRequest.CustPan = request.CustPan;
                insuranceRequest.CustPin = request.CustPin;
                insuranceRequest.EmploymentCategory = request.EmploymentCategory;
                insuranceRequest.EmploymentSector = request.EmploymentSector;
                insuranceRequest.FatherName = request.FatherName;
                insuranceRequest.GST_AMOUNT = request.GST_AMOUNT;
                insuranceRequest.GUARDIANNAME = request.GUARDIANNAME;
                insuranceRequest.GUARDIAN_DOB = request.GUARDIAN_DOB;
                insuranceRequest.GUARDIAN_PHONE = request.GUARDIAN_PHONE;
                insuranceRequest.GUARDIAN_RELATION = request.GUARDIAN_RELATION;
                insuranceRequest.HomeDistance = request.HomeDistance;
                insuranceRequest.HouseCategory = request.HouseCategory;
                insuranceRequest.INSURANCE_AMOUNT = request.INSURANCE_AMOUNT;
                insuranceRequest.INSURANCE_NO = request.INSURANCE_NO;
                insuranceRequest.JobTitle = request.JobTitle;
                insuranceRequest.LandMark = request.LandMark;
                insuranceRequest.LOAN_ID = request.LOAN_ID;
                insuranceRequest.MonthlyFamilyIncome = request.MonthlyFamilyIncome;
                insuranceRequest.MonthlyIncome = request.MonthlyIncome;
                insuranceRequest.NomineeAddress = request.NomineeAddress;
                insuranceRequest.NOMINEEDOB = request.NOMINEEDOB;
                insuranceRequest.NOMINEEGENDER = request.NOMINEEGENDER;
                insuranceRequest.NOMINEENAME = request.NOMINEENAME;
                insuranceRequest.NomineePinCode = request.NomineePinCode;
                insuranceRequest.NOMINEERELATION = request.NOMINEERELATION;
                insuranceRequest.OfficeAddress = request.OfficeAddress;
                insuranceRequest.OfficeContact = request.OfficeContact;
                insuranceRequest.OfficePin = request.OfficePin;

                InsurancePostResponse insurancePostResponse = new InsurancePostResponse();
                InsuranceBLL insuranceManager = new InsuranceBLL();
                insurancePostResponse= insuranceManager.AddInsuranceDtls(insuranceRequest);

                //-------------------------------------------------------------------------------------------------------------------------------

                CombinedAPIManager combinedAPIManager = new CombinedAPIManager();
                CombinedAPIResponse combinedAPIResponse = new CombinedAPIResponse();
                combinedAPIResponse = combinedAPIManager.CombinedAPI();

                response.instResponse = instCollectionResponse;
                response.agreementSaveResponse = agreementSaveResponse;
                response.insurancePostResponse = insurancePostResponse;
                response.OutputMessage = combinedAPIResponse.OutputMessage;
                return response;
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
