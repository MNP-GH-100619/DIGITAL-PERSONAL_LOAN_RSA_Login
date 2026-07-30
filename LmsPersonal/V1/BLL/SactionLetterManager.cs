using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class SactionLetterManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();

        public SactionLetterResponse GetSactionLetterDetails(SactionLetterRequest request)
        {
            SactionLetterResponse response = new SactionLetterResponse();
            try
            {
                string query = string.Empty;
                //query = "select t.loan_id,'https://unsecurepl.manappuram.com/plapi_public/sanctionletter/sactionletter?barnch=' || b.branch_id || '-' || c.branch_name || '&&sanctiondate=' || to_Char(t.loan_date, 'DD/Mon/yyyy') || '&&applicationno=' || t.application_id || '&&applicationdate=' || to_Char(t.loan_date, 'DD/Mon/yyyy') || '&&customerid=' || customer_id || '&&nameofapplicant=' || t.customer_name || '&&presentaddress=' || a.address1 || '&&permanentaddress=' || a.address1 || '&&phoneno=' || b.phone2 || '&&email_id= &&loantype=Personal Loan&&amt_sanctioned=' || t.loan_amount || '&&loan_tenure=' || t.tenure || '&&interest_type=Monthly&&anual_rate_of_interest=' || t.interest_rate || '&&periodicity_of_interest_application=Daily&&security=Not Applicable&&installment_amt=' || installment_amount || '&&advance_emi=0&&insurance_amt=' || e.amount || '&&processing_fee=' || f.amount || '&&upfront_fees_paid=0&&balance_fee=0&&faithfully= &&accepted_by_applicant=' || t.Customer_name || '&&nameapplicant=' || t.Customer_name as Details from mana0809.pl_loan_master t, lms_los.cibilpl a, mana0809.customer b, mana0809.branch_master c, mana0809.pl_loan_installment_dtl d, mana0809.pl_loan_tran e, mana0809.pl_loan_tran f where a.new_account_no = t.loan_id and t.loan_id = d.loan_id and d.installment_no = 1 and e.descr like '%Insurance Amount%' and f.descr like '%Processing Fee%' and t.loan_id in ('"+request.loan_id+"') and b.cust_id = t.customer_id and c.branch_id = b.branch_id and e.loan_no = f.loan_no and e.loan_no = d.loan_id";
                query = "select t.loan_id, 'https://unsecurepl.manappuram.com/plapi_public/sanctionletter/sactionletterpdf?barnch=' || b.branch_id || '-' || c.branch_name || '&&sanctiondate=' || to_Char(t.loan_date, 'DD/Mon/yyyy') || '&&applicationno=' || t.application_id || '&&applicationdate=' || to_Char(t.loan_date, 'DD/Mon/yyyy') || '&&customerid=' || customer_id || '&&nameofapplicant=' || t.customer_name || '&&presentaddress=' || b.house_name||b.locality || '&&permanentaddress=' || b.house_name||b.locality || '&&phoneno=' || b.phone2 || '&&email_id= &&loantype=Personal Loan&&amt_sanctioned=' || t.loan_amount || '&&loan_tenure=' || t.tenure || '&&interest_type=Monthly&&anual_rate_of_interest=' || t.interest_rate || '&&periodicity_of_interest_application=Daily&&security=Not Applicable&&installment_amt=' || installment_amount || '&&advance_emi=0&&insurance_amt=' || e.amount || '&&processing_fee=' || f.amount || '&&upfront_fees_paid=0&&balance_fee=0&&faithfully= &&accepted_by_applicant=' || t.Customer_name || '&&nameapplicant=' || t.Customer_name as Details from mana0809.pl_loan_master t, mana0809.customer b, mana0809.branch_master c, mana0809.pl_loan_installment_dtl d, mana0809.pl_loan_tran e, mana0809.pl_loan_tran f where b.cust_id=t.customer_id and t.loan_id = d.loan_id and d.installment_no = 1 and e.descr like '%Insurance Amount%' and f.descr like '%Processing Fee%' and t.loan_id in ('" + request.loan_id + "') and b.cust_id = t.customer_id and c.branch_id = b.branch_id and e.loan_no = f.loan_no and e.loan_no = d.loan_id";
                //query = "select t.loan_id, 'https://uatonpay.manappuram.com/plapi_public/sanctionletter/sactionletterpdf?barnch=' || b.branch_id || '-' || c.branch_name || '&&sanctiondate=' || to_Char(t.loan_date, 'DD/Mon/yyyy') || '&&applicationno=' || t.application_id || '&&applicationdate=' || to_Char(t.loan_date, 'DD/Mon/yyyy') || '&&customerid=' || customer_id || '&&nameofapplicant=' || t.customer_name || '&&presentaddress=' || b.house_name||b.locality || '&&permanentaddress=' || b.house_name||b.locality || '&&phoneno=' || b.phone2 || '&&email_id= &&loantype=Personal Loan&&amt_sanctioned=' || t.loan_amount || '&&loan_tenure=' || t.tenure || '&&interest_type=Monthly&&anual_rate_of_interest=' || t.interest_rate || '&&periodicity_of_interest_application=Daily&&security=Not Applicable&&installment_amt=' || installment_amount || '&&advance_emi=0&&insurance_amt=' || e.amount || '&&processing_fee=' || f.amount || '&&upfront_fees_paid=0&&balance_fee=0&&faithfully= &&accepted_by_applicant=' || t.Customer_name || '&&nameapplicant=' || t.Customer_name as Details from mana0809.pl_loan_master t, mana0809.customer b, mana0809.branch_master c, mana0809.pl_loan_installment_dtl d, mana0809.pl_loan_tran e, mana0809.pl_loan_tran f where b.cust_id=t.customer_id and t.loan_id = d.loan_id and d.installment_no = 1 and e.descr like '%Insurance Amount%' and f.descr like '%Processing Fee%' and t.loan_id in ('" + request.loan_id + "') and b.cust_id = t.customer_id and c.branch_id = b.branch_id and e.loan_no = f.loan_no and e.loan_no = d.loan_id";
                List<SactionLetterProperties> list = objDbConnectionHandler.GetRecords<SactionLetterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (list != null)
                {
                    response.data = list;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.success;
                    return response;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
                return response;
            }
        }
    }
}
