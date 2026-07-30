using Dapper;
using DataAccessLibrary;
using LMSAPI.V1.Models.Request;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class CollectionManager1
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        AppConfiguration c = new AppConfiguration();
        //   PassswordUtility objPassword = new PassswordUtility();
        public LoanDetailsResponse1 GetLoanDetails(LoanGetDataRequest1 _loanGetDataRequest)
        {
            LoanDetailsResponse1 loanDtlsResponse = new LoanDetailsResponse1();
            try
            {

                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select lms_los.fn_LoanDetailsWithDate1('" + _loanGetDataRequest.LOAN_ID + "'," + _loanGetDataRequest.TYPE_ID + ",'" + _loanGetDataRequest.valueDt + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('|');
                    List<LoandetailsProperties1> loanDetailsList = new List<LoandetailsProperties1>();
                    LoandetailsProperties1 loanDetailsProperties = new LoandetailsProperties1();
                    loanDetailsProperties.NEXT_INSTALLMENT = Convert.ToDecimal(loanDetails[0]);
                    loanDetailsProperties.LATE_FEE = Convert.ToDecimal(loanDetails[1]);
                    loanDetailsProperties.OTHER_CHARGES = Convert.ToDecimal(loanDetails[2]);
                    loanDetailsProperties.CURRENT_DUE = Convert.ToDecimal(loanDetails[3]);
                    loanDetailsProperties.AMT_TO_BE_PAID = Convert.ToDecimal(loanDetails[4]);
                    loanDetailsProperties.DUE_DATE = Convert.ToString(loanDetails[5]);
                    // loanDetailsProperties.DUE_DATE = Convert.ToDateTime(DateTime.ParseExact(loanDetails[5], "dd-MMM-yyyy", CultureInfo.InvariantCulture));
                    loanDetailsProperties.SETTLEMENT_VALUE = Convert.ToDecimal(loanDetails[6]);
                    loanDetailsProperties.OUTSTANDING_BALANCE = Convert.ToDecimal(loanDetails[7]);
                    loanDetailsProperties.ACC_INTEREST = Convert.ToDecimal(loanDetails[8]);
                    loanDetailsProperties.InstallmentAmount = Convert.ToDecimal(loanDetails[9]);
                    loanDetailsList.Add(loanDetailsProperties);

                    loanDtlsResponse.loanDetailsList = loanDetailsList;
                    loanDtlsResponse.status.code = APIStatus.success;
                    loanDtlsResponse.status.message = "Success";
                    loanDtlsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    loanDtlsResponse.status.code = APIStatus.no_Data_Found;
                    loanDtlsResponse.status.message = "No Data Found";
                    loanDtlsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                loanDtlsResponse.status.flag = ProcessStatus.failed;
                loanDtlsResponse.status.code = APIStatus.exception;
                loanDtlsResponse.status.message = ex.Message;
                // string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getLoanDetails", _loanGetDataRequest.ToString(), ex.Message.ToString(), null);

            }
            return loanDtlsResponse;
        }
        public InstallmentDtlResponse GetCustomerDetails(CustomerGetRequest _customerGetRequest)
        {
            InstallmentDtlResponse customerDetailsResponse = new InstallmentDtlResponse();
            DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string query = string.Empty;
                string loanData = objDbConnectionHandler.GetRecord<string>("select lms_los.fn_collection_sch('" + _customerGetRequest.LOGIN_ID + "') from dual", DbConnectionHandler.SQLMode.Query, null);
                if (loanData != null)
                {
                    string[] loanDetails = loanData.Split('^');
                    List<InstallmentDtlProperties> loanDetailsList = new List<InstallmentDtlProperties>();
                    InstallmentDtlProperties loanDetailsProperties = new InstallmentDtlProperties();
                    loanDetailsProperties.mx_inst = Convert.ToDecimal(loanDetails[0]);
                    loanDetailsProperties.mx_Tenure = Convert.ToDecimal(loanDetails[1]);
                    loanDetailsProperties.Balance = Convert.ToDecimal(loanDetails[2]);
                    loanDetailsList.Add(loanDetailsProperties);
                    customerDetailsResponse.instDetailsList = loanDetailsList;
                    customerDetailsResponse.status.code = APIStatus.success;
                    customerDetailsResponse.status.message = "Success";
                    customerDetailsResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    customerDetailsResponse.status.code = APIStatus.no_Data_Found;
                    customerDetailsResponse.status.message = "No Data Found";
                    customerDetailsResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                customerDetailsResponse.status.flag = ProcessStatus.failed;
                customerDetailsResponse.status.code = APIStatus.exception;
                customerDetailsResponse.status.message = ex.Message;
                //string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/getInstDetails", _customerGetRequest.ToString(), ex.Message.ToString(), null);

            }
            return customerDetailsResponse;
        }
     //   public CollectionGetApprovalResponse GetSettlementDtlForApproval(settlementApprovalgetRequest request)
     //   {
     //       CollectionGetApprovalResponse response = new CollectionGetApprovalResponse();
     //       string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from loan_master l where l.loan_id = '" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
     //       string query = "select* from LOAN_COLLECTIONDTL where loan_id='" + request.loan_id + "' and FIRM_ID = " + request.firm_id + " and PRODUCT_ID = " + request.Product_id + " and BRANCH_ID =" + request.branch_id + " and APPROVED_BY is null";
     //       string query = "select loan_id " +
     // " , product_id " +
     // " , firm_id " +
     // " , branch_id " +
     // " , to_char(loan_date,'dd/MM/yyyy')  loan_date" +
     // " , to_char(value_date,'dd/MM/yyyy') value_date " +
     // " , customer_id  cust_id " +
     // " , customer_name cust_name " +
     // " , loan_amount " +
     // " , installment_paid " +
     // " , total_installment " +
     // " , unpaid_installment " +
     // " , principal_outstanding " +
     // " , interest_on_above " +
     // " , balance_on_account " +
     // " , overdue_interest " +
     // " , other_charges " +
     // " , settlement_amount " +
     // " ,FINAL_SETTLEMENT_VALUE  final_amount" +
     // " , waiver_amount " +
     // " , remarks " +
     // " , reason_id " +
     // " , enter_date " +
     // " , enter_by " +
     // " , approved_date " +
     // " , approved_by " +
     // " , attachement " +
     // " , approve_ind " +
     // " , attachement_ext " +
     // " , attachement_type " +
     // " , attachementname " +
     //" ,  ENTER_BY REQUESTED_BY " +
     //" ,  fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME " +
     //" ,  ENTER_DATE REQUESTED_ON " +
     //" , LEGALLY_IND Legally " +
     //" , SETTLEMENT_IND SettlementFlag " +
     //" , ADDITIONAL_CHARGE AdditionalCharge " +
     //" ,CHARGE_TAX_AMOUNT  TaxAmount" +
     //" ,CHARGE_TAXABLE_AMOUNT  TaxableAmount " +
     //" ,SALES_PRICE " +
     //" ,document_id " +
     //",FORE_CLOSURE_PERCENT" +
     // " from loan_collectiondtl where loan_id='" + request.loan_id + "' and FIRM_ID = " + request.firm_id + " and PRODUCT_ID = " + productid + " and BRANCH_ID =" + request.branch_id + " and APPROVED_BY is null";

     //       List<SettlementtDtlProperties> SettlementList = objDbConnectionHandler.GetRecords<SettlementtDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);



     //       query = "select  1 slno,t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
     //                 " from LOAN_COLL_WAIVERBIFURICATION t " +
     //                 " where t.loan_id = '" + request.loan_id + "' and t.charge_name!='Total' " +
     //                 " union all " +
     //                 "select  999 slno,t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
     //                 " from LOAN_COLL_WAIVERBIFURICATION t " +
     //                 " where t.loan_id = '" + request.loan_id + "' and t.charge_name ='Total' order by slno";
     //       List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

     //       query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, charge_rate  ChargeRate ,to_char(computed_on,'dd/MM/yyyy') ComputedOn, " +
     //               " amount  Amount ,total_charge_amount TotalChargedAmount , tax_amount TaxAmount ,taxable_amount TaxableAmount" +
     //          " from LOAN_COLL_CHARGE_DETAIL t " +
     //          " where t.loan_id = '" + request.loan_id + "'";
     //       List<loansettleadditionalchargeProperties> loanchargelist = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
     //       string queryy = "select t.lan_linked_app_id from loan_master t  where t.loan_id ='" + request.loan_id + "' ";
     //       object linkedloanid = objDbConnectionHandler.ExecuteScalar<object>(queryy, DbConnectionHandler.SQLMode.Query, null);
     //       if (linkedloanid == null)
     //       {
     //           string queryy1 = "select t.loan_id loanid  from loan_master t  where t.lan_linked_app_id ='" + request.loan_id + "' ";
     //           // object linkedloanid = objDbConnectionHandler.ExecuteNonQuery<object>(queryy1, DbConnectionHandler.SQLMode.Query, null);
     //           List<linkedloanProperties> linkedloanlist = objDbConnectionHandler.GetRecords<linkedloanProperties>(queryy1, DbConnectionHandler.SQLMode.Query, null);

     //           for (int i = 0; i < linkedloanlist.Count; i++)
     //           {
     //               if (i == 0)
     //               {
     //                   linkedloanid = linkedloanlist[i].loanid;
     //               }
     //               else
     //               {
     //                   linkedloanid = linkedloanid + "," + linkedloanlist[i].loanid;
     //               }

     //           }

     //       }
     //       if (linkedloanid != null)
     //       {
     //           SettlementList[0].linkedloanid = linkedloanid.ToString();
     //       }
     //       if (SettlementList.Count() > 0)
     //       {
     //           if (SettlementList[0].ATTACHEMENT == null)
     //           {
     //               LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();

     //               loanClosureDocument = Get(SettlementList[0].document_id);
     //               if (loanClosureDocument == null)
     //               {
     //                   SettlementList[0].ATTACHEMENT = null;
     //                   SettlementList[0].attachement_Ext = null;
     //               }
     //               else
     //               {
     //                   SettlementList[0].ATTACHEMENT = loanClosureDocument.Data;
     //                   SettlementList[0].attachement_Ext = loanClosureDocument.Extension;
     //               }
     //           }


     //           response.SettlementList = SettlementList;
     //           response.loanDataList = loanDetailsList;
     //           response.loanChargeList = loanchargelist;
     //           response.status.code = APIStatus.success;
     //           response.status.message = "Success";
     //           response.status.flag = ProcessStatus.success;
        
            
     //       else
     //       {
     //               response.status.code = APIStatus.no_Data_Found;
     //               response.status.message = "Loan A/C Closure Request details not found";
     //               response.status.flag = ProcessStatus.failed;
     //           }
     //           return response;
     //       }

            public SettlementResponse adddata(settlementRequest Request)
            {
                SettlementResponse response = new SettlementResponse();
                List<string> CMD = new List<string>();
                List<string> CMD1 = new List<string>();
                byte[] Data = null;
                DynamicParameters dynamicParameters1 = new DynamicParameters();
                DynamicParameters[] dynamicParameterList2 = new DynamicParameters[1];
                string query = "select count(*) from lms_los.tbl_settlement_approval t where t.loan_id='" + Request.loan_id + "'";
                int Count = objDbConnectionHandler.GetRecord<int>(query, DbConnectionHandler.SQLMode.Query, null);
                if (Count > 0)
                {

                    response.Message = "Already Added";




                }
                else
                {
                    //string query1 = "insert into lms_los.tbl_settlement_approval(loan_id, collection_date, request_by, requested_on,  status, amount)values('" + Request.loan_id + "','" + Request.collection_date + "','" + Request.request_by + "','" + Request.requested_on + "','" + Request.status + "','" + Request.amount + "')";
                    if (!string.IsNullOrEmpty(Request.attachment))
                    {
                        CMD.Add("insert into lms_los.tbl_settlement_approval(loan_id, collection_date, userid,attachementName,attachement_Ext,attachement_type,AMOUNT,EMP_NAME)values('" + Request.loan_id + "',to_date('" + Request.collection_date + "','dd-mm-yyyy'),'" + Request.user_id + "','"+Request.attachementName+"','"+Request.attachement_Ext+"','"+Request.attachement_type+"',"+Request.amount+",'"+Request.emp_name+"')");
                        try
                        {
                            Data = Convert.FromBase64String(Request.attachment);
                            dynamicParameters1.Add("data", Data, DbType.Binary, ParameterDirection.Input);
                            //Data1 = Convert.FromBase64String(request.legalCertificate);
                            // dynamicParameters1.Add("data1", Data1, DbType.Binary, ParameterDirection.Input);





                        }
                        catch (Exception e)
                        {
                            response.status.code = APIStatus.invalidParameterValue;
                            response.status.message = "Please provide a valid document";
                            response.status.flag = ProcessStatus.success;
                            return response;
                        }
                        CMD1.Add("update lms_los.tbl_settlement_approval set  attachment=:data  where loan_id='" + Request.loan_id + "'");
                        // CMD1.Add("update lms_los.tbl_loan_accountstatus set  legalCertificate=:data1 where loanId='" + request.loanId + "'");
                        dynamicParameterList2[0] = dynamicParameters1;
                        // dynamicParameterList2[1] = dynamicParameters1;
                        int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);

                        if (result > 0)
                        {


                            int result2 = objDbConnectionHandler.ExecuteNonQuery(CMD1.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList2);
                            //int result2 = dbConnectionHandler.ExecuteNonQuery(null,upParam);
                            if (result2 > 0)
                            {
                                response.status.code = APIStatus.success;
                                response.status.message = "Success";
                                response.Message = "Requested Successfully";
                                response.status.flag = ProcessStatus.success;
                            }
                            else
                            {


                                response.status.code = APIStatus.failed;
                                response.status.message = "failed to upload";
                                response.Message = "failed";
                                response.status.flag = ProcessStatus.failed;
                            }

                        }
                        else
                        {
                            response.status.code = APIStatus.failed;
                            response.status.message = "Failed";
                            response.Message = "Failed";
                            response.status.flag = ProcessStatus.failed;
                        }
                    }

                }

                return response;

            }
            public settlemnetDocResponse GetDoc(settlementDocRequest request)
            {
                objDbConnectionHandler = new DbConnectionHandler();

                settlemnetDocResponse Response = new settlemnetDocResponse();

                //LoansNewManager loansManager = new LoansNewManager();
                try
                {
                    string query = "select t.collection_date, t.attachment,t.userid,t.attachementName,t.attachement_Ext,t.attachement_type,t.amount,t.emp_name  from lms_los.tbl_settlement_approval t where t.loan_id='" + request.loan_id + "'";

                    Response.SettlementList = objDbConnectionHandler.GetRecords<settlementProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                    if (Response.SettlementList.Count > 0)
                    {

                        Response.status.code = APIStatus.success;
                        Response.status.message = "Success";
                        Response.status.flag = ProcessStatus.success;
                    }
                    else
                    {
                        Response.status.code = APIStatus.no_Data_Found;
                        Response.status.message = "No Data Found";
                        Response.status.flag = ProcessStatus.success;
                    }
                }
                catch (Exception ex)
                {
                    Response.status.flag = ProcessStatus.failed;
                    Response.status.code = APIStatus.exception;
                    Response.status.message = "Internal Server Error";
                    // string errorcode = objDbConnectionHandler.InsertErrorLog("CollectionReversal/getCollectionData", _loanDataRequest.ToString(), ex.Message.ToString(), null);

                }
                return Response;

            }
            public CollectionApprovalResponse SettlementDtlApprovalPost(settlementApprovalRequest request)
            {
                CollectionApprovalResponse collectionResponse = new CollectionApprovalResponse();
                objDbConnectionHandler = new DbConnectionHandler();
                try
                {
                    List<string> CMD = new List<string>();
                    int result = 0;
                    string query = "select nvl(enter_by,'0') from lms_los.LOAN_COLLECTIONDTL where loan_id='" + request.loan_id + "'";
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == request.User_id)
                    {
                        collectionResponse.status.message = "Maker and Author should not be same";
                        collectionResponse.status.flag = ProcessStatus.failed;
                        return collectionResponse;
                    }
                    /// if(request.flag==1)
                    // {
                    //    CMD.Add("update LOAN_COLLECTIONDTL set APPROVE_IND ='Y' , APPROVED_BY ='" + request.User_id + "' ,  APPROVED_DATE =sysdate  where loan_id ='" + request.loan_id + "' and product_id = " + request.Product_id);
                    //}
                    //int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    //if (result > 0)
                    //{
                    if (request.flag == 1)
                    {
                        string strings;

                        DynamicParameters param1 = new DynamicParameters();
                        param1.Add("CustId", request.CUST_ID, DbType.String, ParameterDirection.Input, 30);
                        param1.Add("LoanId", request.loan_id, DbType.String, ParameterDirection.Input);
                        param1.Add("CollectionAmt", request.COLLECTION_AMT, DbType.Decimal, ParameterDirection.Input);
                        param1.Add("WaiverAmt", request.waiveramount, DbType.Decimal, ParameterDirection.Input);
                        param1.Add("AdditionalCharge", request.AdditionalCharges, DbType.Decimal, ParameterDirection.Input);
                        param1.Add("PaymentDtls", request.PAYMENT_DTLS, DbType.String, ParameterDirection.Input, 4000);
                        param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 500);
                        objDbConnectionHandler.ExecuteNonQuery("lms_los.Sp_Loan_SettlementWaiverDtl", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                        strings = param1.Get<string>("OutputMessage").ToString();

                        if (strings != "-1")
                        {

                            string[] custDetails = strings.Split('^');
                            if (custDetails[1] == "1")
                            {

                                #region refund
                                //if (request.attachement != null)
                                //{
                                //    List<string> cmd = new List<string>();
                                //    DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                                //    DynamicParameters dynamicParameters = new DynamicParameters();
                                //    dynamicParameters.Add("image", Convert.FromBase64String(request.attachement), DbType.Binary, ParameterDirection.Input);
                                //    cmd.Add("insert into TBL_LOAN_SETLLEMENT_DTL (loan_id,attachement,collectionid) values('" + request.loan_id + "',:image," + custDetails[2] + ")");
                                //    dynamicParameterList[0] = dynamicParameters;
                                //    result = objDbConnectionHandler.ExecuteNonQuery(cmd.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                                //}
                                //if (settlementRequest.COLLECTION_AMT < 0)
                                //{
                                //    int acctno = objDbConnectionHandler.ExecuteNonQuery("select fn_accountname(9," + settlementRequest.PRODUCT_ID + ") from dual", DbConnectionHandler.SQLMode.Query, null);
                                //    int refund = objDbConnectionHandler.ExecuteNonQuery("insert into transaction_detail(firm_id,branch_id,module_id,transno,ref_id,account_no,type,amount,tra_dt,pay_mode,value_dt,descr,userid,trans_id,contra_no,narration) " +
                                //                                                        "values(1,1,1,0," + settlementRequest.LOAN_ID + "," + acctno + ",'D'," + settlementRequest.COLLECTION_AMT + ",sysdate,'TR',sysdate,null,null,null,null,null ", DbConnectionHandler.SQLMode.Query, null);
                                //}

                                #endregion

                                //if (request.firm_id == "4")
                                //{
                                //    string lon = request.loan_id;
                                //    string res = lon.Substring(lon.Length - 4);
                                //    string query1 = "select t.PRIMARY_PHONE from customer t where t.CUST_ID='" + request.CUST_ID + "'";
                                //    string mobileNo = objDbConnectionHandler.GetRecord<string>(query1, DbConnectionHandler.SQLMode.Query, null);

                                //    string smsContent = "Thank you for closing your loan A/C No." + res + " on " + DateTime.Now + " by paying Rs " + request.COLLECTION_AMT + " (last paid amount). Manappuram Asset Finance Ltd";

                                //    sendSMS(mobileNo, smsContent, lon);
                                //}


                                collectionResponse.outputMessage = "Successfully Updated";
                                collectionResponse.status.code = APIStatus.success;
                                collectionResponse.status.message = custDetails[0];
                                collectionResponse.status.flag = ProcessStatus.success;
                            }
                            if (custDetails[1] == "0")
                            {
                                collectionResponse.outputMessage = custDetails[0];
                                collectionResponse.status.code = APIStatus.failed;
                                collectionResponse.status.message = strings;
                                collectionResponse.status.flag = ProcessStatus.failed;
                            }


                        }
                        else
                        {
                            collectionResponse.outputMessage = "Failed";
                            collectionResponse.status.code = APIStatus.failed;
                            collectionResponse.status.message = strings;
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }
                    }

                    if (request.flag == 2)
                    {
                        string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from mana0809.pl_loan_master l where l.loan_id = '" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
                        CMD.Add("update lms_los.LOAN_COLLECTIONDTL set APPROVE_IND ='N' , APPROVED_BY ='" + request.User_id + "' ,  APPROVED_DATE =sysdate  where loan_id ='" + request.loan_id + "' and product_id = " + productid);
                        result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                        if (result > 0)
                        {
                            collectionResponse.outputMessage = "Successfully Rejected";
                            collectionResponse.status.code = APIStatus.success;
                            collectionResponse.status.message = "Loan closure rejected successfully";
                            collectionResponse.status.flag = ProcessStatus.success;
                        }
                        else
                        {
                            collectionResponse.outputMessage = "Failed";
                            collectionResponse.status.code = APIStatus.failed;
                            collectionResponse.status.message = "Failed";
                            collectionResponse.status.flag = ProcessStatus.failed;
                        }

                    }

                }

                catch (Exception ex)
                {
                    collectionResponse.status.flag = ProcessStatus.failed;
                    collectionResponse.status.code = APIStatus.exception;
                    collectionResponse.status.message = "Internal Server Error";
                    //string errorcode = objDbConnectionHandler.InsertErrorLog("Collection1/SettlementDtlApprovalPost", request.ToString(), ex.Message.ToString(), null);

                }
                return collectionResponse;
            }
        public CollectionGetApprovalResponse GetSettlementDtlForApproval(settlementApprovalgetRequest request)
        {
            CollectionGetApprovalResponse response = new CollectionGetApprovalResponse();
            string productid = objDbConnectionHandler.GetRecord<string>("select l.PRODUCT_ID productid from mana0809.pl_loan_master l where l.loan_id = '" + request.loan_id + "'", DbConnectionHandler.SQLMode.Query, null);
            // string query = "select* from LOAN_COLLECTIONDTL where loan_id='" + request.loan_id + "' and FIRM_ID = " + request.firm_id + " and PRODUCT_ID = " + request.Product_id + " and BRANCH_ID ="+request.branch_id + " and APPROVED_BY is null";
            string query = "select loan_id " +
      " , product_id " +
      " , firm_id " +
      " , branch_id " +
      " , to_char(loan_date,'dd/MM/yyyy')  loan_date" +
      " , to_char(value_date,'dd/MM/yyyy') value_date " +
      " , customer_id  cust_id " +
      " , customer_name cust_name " +
      " , loan_amount " +
      " , installment_paid " +
      " , total_installment " +
      " , unpaid_installment " +
      " , principal_outstanding " +
      " , interest_on_above " +
      " , balance_on_account " +
      " , overdue_interest " +
      " , other_charges " +
      " , settlement_amount " +
      " ,FINAL_SETTLEMENT_VALUE  final_amount" +
      " , waiver_amount " +
      " , remarks " +
      " , reason_id " +
      " , enter_date " +
      " , enter_by " +
      " , approved_date " +
      " , approved_by " +
      " , attachement " +
      " , approve_ind " +
      " , attachement_ext " +
      " , attachement_type " +
      " , attachementname " +
     " ,  ENTER_BY REQUESTED_BY " +
     " ,  fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME " +
     " ,  ENTER_DATE REQUESTED_ON " +
     " , LEGALLY_IND Legally " +
     " , SETTLEMENT_IND SettlementFlag " +
     " , ADDITIONAL_CHARGE AdditionalCharge " +
     " ,CHARGE_TAX_AMOUNT  TaxAmount" +
     " ,CHARGE_TAXABLE_AMOUNT  TaxableAmount " +
     " ,SALES_PRICE " +
     " ,document_id " +
     ",FORE_CLOSURE_PERCENT" +
      " from lms_los.loan_collectiondtl where loan_id='" + request.loan_id + "' and FIRM_ID = " + request.firm_id + " and PRODUCT_ID = " + productid + " and BRANCH_ID =" + request.branch_id + " and APPROVED_BY is null";

            List<SettlementtDtlProperties> SettlementList = objDbConnectionHandler.GetRecords<SettlementtDtlProperties>(query, DbConnectionHandler.SQLMode.Query, null);



            query = "select  1 slno,t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
                      " from lms_los.LOAN_COLL_WAIVERBIFURICATION t " +
                      " where t.loan_id = '" + request.loan_id + "' and t.charge_name!='Total' " +
                      " union all " +
                      "select  999 slno,t.charge_id ChargeId, t.charge_name  ChargeName, Charge_amount  ChargeAmount , closure_waived_amount ClosureChargeAmount" +
                      " from lms_los.LOAN_COLL_WAIVERBIFURICATION t " +
                      " where t.loan_id = '" + request.loan_id + "' and t.charge_name ='Total' order by slno";
            List<WaiverBifuricationProperties> loanDetailsList = objDbConnectionHandler.GetRecords<WaiverBifuricationProperties>(query, DbConnectionHandler.SQLMode.Query, null);

            query = "select  t.charge_id ChargeId, t.charge_name  ChargeName, charge_rate  ChargeRate ,to_char(computed_on,'dd/MM/yyyy') ComputedOn, " +
                    " amount  Amount ,total_charge_amount TotalChargedAmount , tax_amount TaxAmount ,taxable_amount TaxableAmount" +
               " from lms_los.LOAN_COLL_CHARGE_DETAIL t " +
               " where t.loan_id = '" + request.loan_id + "'";
            List<loansettleadditionalchargeProperties> loanchargelist = objDbConnectionHandler.GetRecords<loansettleadditionalchargeProperties>(query, DbConnectionHandler.SQLMode.Query, null);
            //string queryy = "select t.lan_linked_app_id from loan_master t  where t.loan_id ='" + request.loan_id + "' ";
            //object linkedloanid = objDbConnectionHandler.ExecuteScalar<object>(queryy, DbConnectionHandler.SQLMode.Query, null);
            //if (linkedloanid == null)
            //{
            //    string queryy1 = "select t.loan_id loanid  from loan_master t  where t.lan_linked_app_id ='" + request.loan_id + "' ";
            //    // object linkedloanid = objDbConnectionHandler.ExecuteNonQuery<object>(queryy1, DbConnectionHandler.SQLMode.Query, null);
            //    List<linkedloanProperties> linkedloanlist = objDbConnectionHandler.GetRecords<linkedloanProperties>(queryy1, DbConnectionHandler.SQLMode.Query, null);

            //    for (int i = 0; i < linkedloanlist.Count; i++)
            //    {
            //        if (i == 0)
            //        {
            //            linkedloanid = linkedloanlist[i].loanid;
            //        }
            //        else
            //        {
            //            linkedloanid = linkedloanid + "," + linkedloanlist[i].loanid;
            //        }

            //    }

            //}
            //if (linkedloanid != null)
            //{
            //    SettlementList[0].linkedloanid = linkedloanid.ToString();
            //}
            if (SettlementList.Count() > 0)
            {
                //if (SettlementList[0].ATTACHEMENT == null)
                //{
                //    LoanClosureDocumentProperties loanClosureDocument = new LoanClosureDocumentProperties();

                //    loanClosureDocument = Get(SettlementList[0].document_id);
                //    if (loanClosureDocument == null)
                //    {
                //        SettlementList[0].ATTACHEMENT = null;
                //        SettlementList[0].attachement_Ext = null;
                //    }
                //    else
                //    {
                //        SettlementList[0].ATTACHEMENT = loanClosureDocument.Data;
                //        SettlementList[0].attachement_Ext = loanClosureDocument.Extension;
                //    }
                //}


                response.SettlementList = SettlementList;
                response.loanDataList = loanDetailsList;
                response.loanChargeList = loanchargelist;
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            else
            {
                response.status.code = APIStatus.no_Data_Found;
                response.status.message = "Loan A/C Closure Request details not found";
                response.status.flag = ProcessStatus.failed;
            }
            return response;
        }


    }

    }






