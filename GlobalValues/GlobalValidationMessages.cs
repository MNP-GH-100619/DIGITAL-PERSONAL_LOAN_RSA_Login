using System;
using System.Collections.Generic;
using System.Text;

namespace GlobalValues
{
    public static class GlobalValidationMessages
    {
       
     
    }
    public static class CustomerValidationMessages
    {        
        public static class Required
        {
            public const string firmID = "firm id is required";
            public const string branchID = "branch id is required";
            public const string userID = "user id is required";
            
            public const string status = "Status is required";
            public const string code = "Code is required";           
            public const string loanAmount = "Loan amount is required";
            public const string durat = "Duration is required";
            public const string tenure = "Tenure is required";
            public const string ROI = "ROI is required";
            public const string intType = "Interest type is required";
            public const string loanType = "Loan type is required";
            public const string collType = "Collection type is required";


            public const string State = "State is required";
            public const string CommonDataType = "Common data type is required";
            public const string Product = "Product is required";
            public const string Charges = "Charges is required";
            public const string LoanClassification = "Loan Classification is required";
            public const string Customer = "Customer is required";
            public const string LoanNo = "Loan No is required";
            public const string AccountNo = "Account No is required";
            public const string Country = "Country is required";
            public const string EnteredBy = "Entered by is required";
            public const string siganture = "signature is required";
            public const string empCode = "Employee code  is required";
            public const string token = "Token is required";
            public const string mobileNo = "Mobile number is required";
            public const string otp = "OTP is required";
            public const string loginKey = "login key is required";
            public const string signature = "signature is required";
            public const string Message = "Message is required";
            public const string smsaccountType = "Sms account type is required";
        }
        public static class Invalid
        {
            public const string firmID = "please use valid firm id";
            public const string branchID = "please use valid branch id";
            public const string userID = "please login to get valid user id";
          
            public const string duration = "please use valid duration";
            public const string loanType = "please use valid loan type";
            public const string roi = "please use valid roi";
            public const string loanamount = "please use valid loan amount";
            public const string tenure = "please use valid tenure";
            public const string inttype = "please use valid interest type";
            public const string colltype = "please use valid collection type";

            public const string State = "please use valid state";
            public const string Status = "please use valid status";
            public const string CommonDataType = "please use valid common datatype";
            public const string Product = "please use valid product";
            public const string Charges = "please use valid charges";
            public const string LoanClassification = "please use valid loan classification";
            public const string Customer = "please use valid customer";
            public const string AccountNo = "please use valid account no";
            public const string Country = "please use valid country id";

            public const string validDecimal = "Valid Decimal number with maximum 2 decimal places";
            public const string validName = "Length exceeds maximum";
            public const string empCode = "please use valid employee code";
            public const string mobileNo = "Mobile number must be numeric";
            public const string mobileNoLength = "Invalid mobile number";
            public const string otp = "Please use valid OTP";
            public const string MessageLength = "The Message max length should be 160 digits.";
            public const string smsaccountType = "Please use valid SMS Account type";
        }

        
    }
   
}
