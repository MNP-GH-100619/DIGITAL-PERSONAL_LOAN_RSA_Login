using APIBaseClassLibrary.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LmsPersonal.V1.Models.Properties;


namespace LmsPersonal.V1.Models.Response
{
   
    public class CAMReportResponse : BaseResponse
    {
        public List<CAMApplicationProperties> applicationList { get; set; }
        public List<CAMLoanProperties> loanList { get; set; }
        public List<CAMBankProperties> bankList { get; set; }
        public List<CAMIdentityProperties> kycList { get; set; }
        public List<CAMNomineeProperties> nomineeList { get; set; }
        public List<CAMEmploymentProperties> empList { get; set; }
        public List<CAMIncomeProperties> incomeList { get; set; }
        public List<CAMAddressProperties> addressList { get; set; }
        public List<CAMKYCIdentityProperties> kycidentityList { get; set; }
        public List<CAMKYCAddressProperties> kycaddressList { get; set; }

    }
}
