namespace LmsPersonal.V1.Models.Request
{
    public class VerifyCustomerOTPRequest
    {
        public string OTP { get; set; }

        public string customerId { get; set; }
    }
}
