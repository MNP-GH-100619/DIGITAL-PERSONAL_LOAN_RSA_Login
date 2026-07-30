using Dapper;
using DataAccessLibrary;
using LmsPersonal.V1.Models.Properties;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class WaiverManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public WaiverEntryResponse GetWaiverDetailsForEntry(WaiverEntryRequest _waiveRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            WaiverEntryResponse waiveResponse = new WaiverEntryResponse();
            try
            {
                //string query = "select b.loan_id ,nvl(a.RECEIVED_DATE,a.CHARGE_DATE)     ReceivableDate, " +
                //                " a.CHARGE_ID     ChargeCode, " +
                //                " null ChargeAmt, " +
                //                " b.customer_name BusinessPartner, " +
                //                " a.charge_name ChargeDescription, " +
                //                " a.due_amount DueAmount, " +
                //                " a.TAX_AMOUNT TaxAmount, " +
                //                " a.overdue_amount OverDueAmout, " +
                //                " c.WAIVER_TAX_IND  WaiverTaxInd," +
                //                " a.TRANS_ID " +
                //                " from LOAN_CHARGE_DETAIL a,loan_master b,CHARGE_MASTER c " +
                //                " where b.LOAN_ID =  '" + _waiveRequest.LoanID +
                //                "' and b.LOAN_ID = a.LOAN_ID  and a.CHARGE_ID = c.CHARGE_ID and NVL(a.WAIVER_IND,'N') = 'N' and c.product_id=b.product_id ";
                string query = "select * from (select b.loan_id ,                          " +
                                                     "a.RECEIVED_DATE      ReceivableDate, " +
                                                     "to_char(a.CHARGE_ID)     ChargeCode, " +
                                                     "null ChargeAmt,                      " +
                                                     "b.customer_name BusinessPartner,     " +
                                                     "a.charge_name ChargeDescription,     " +
                                                     "a.due_amount DueAmount,              " +
                                                     "a.TAX_AMOUNT TaxAmount,              " +
                                                     "a.overdue_amount OverDueAmout,       " +
                                                     "c.WAIVER_TAX_IND WaiverTaxInd,       " +
                                                     "a.TRANS_ID                           " +
                                               "from lms_los.pl_LOAN_CHARGE_DETAIL a,                 " +
                                                    "mana0809.pl_loan_master b,                        " +
                                                    "lms_los.pl_CHARGE_MASTER c                        " +
                                              "where b.LOAN_ID = '" + _waiveRequest.LoanID + "'" +
                                                "and b.LOAN_ID = a.LOAN_ID                  " +
                                                "and a.CHARGE_ID = c.CHARGE_ID              " +
                                                "and NVL(a.WAIVER_IND,'N') = 'N'            " +
                                          "union                                            " +
                                          "select b.loan_id ,                               " +
                                                 "to_date(aa.rcvd_on,'dd/MM/yyyy') ReceivableDate,                " +
                                                 "'25' ChargeCode,                " +
                                                 "null ChargeAmt,                           " +
                                                 "b.customer_name BusinessPartner,          " +
                                                 "'Cheque Bounce Charge' ChargeDescription,          " +
                                                 "aa.bounce_charge DueAmount,                         " +
                                                 "round((aa.bounce_charge*100)/118,2) TaxAmount,                          " +
                                                 "aa.bounce_charge OverDueAmout,            " +
                                                 "'1'  WaiverTaxInd,                        " +
                                                 "aa.collection_id                          " +
                                           "from lms_los.pl_collection_bounce_chargedtl aa,           " +
                                                 "mana0809.pl_loan_master b,                            " +
                                                 "lms_los.pl_reason_master r                           " +
                                "where aa.LOAN_ID = " + _waiveRequest.LoanID + "             " +
                                "and b.LOAN_ID = aa.LOAN_ID                                 " +
                                "and NVL(aa.WAIVER_IND,'N') = 'N'  and    r.reason_id=2       " +
                                "and r.reason_code = aa.reason_code)";
                List<WaiverEntryProperties> waiveList = objDbConnectionHandler.GetRecords<WaiverEntryProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (waiveList.Count() > 0)
                {
                    waiveResponse.waiveList = waiveList;
                    waiveResponse.status.code = APIStatus.success;
                    waiveResponse.status.flag = ProcessStatus.success;
                    waiveResponse.status.message = "Success";
                }
                else
                {
                    waiveResponse.status.code = APIStatus.no_Data_Found;
                    waiveResponse.status.message = "No Data Found";
                    waiveResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                waiveResponse.status.flag = ProcessStatus.failed;
                waiveResponse.status.code = APIStatus.exception;
                waiveResponse.status.message = ex.Message;
            }
            return waiveResponse;
        }
        public WaiverResponse GetCustomersForWaiverApproval(WaiverCustRequest _waiveRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            WaiverResponse waiveResponse = new WaiverResponse();
            try
            {
                string query = "select '0' application_id,'-- Select Customer --' Address from dual union all " +
                               " select distinct a.application_id,a.loan_id||'-'|| " +
                               " t.name " +
                               " from mana0809.pl_customer t " +
                               " ,mana0809.pl_loan_master a, lms_los.pl_loan_waiver_dtl b " +
                               " where b.firm_id = '" + _waiveRequest.FIRM_ID + "'" +
                               " and a.customer_id = t.cust_id " +
                               " and b.loan_id = a.loan_id " +
                               " and b.approvedby is null " +
                               " and b.branch_id = '" + _waiveRequest.BRANCH_ID + "'";
                List<CustomerProperties> custList = objDbConnectionHandler.GetRecords<CustomerProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (custList.Count() > 0)
                {
                    waiveResponse.custList = custList;
                    waiveResponse.status.code = APIStatus.success;
                    waiveResponse.status.flag = ProcessStatus.success;
                    waiveResponse.status.message = "Success";
                }
                else
                {
                    waiveResponse.status.code = APIStatus.no_Data_Found;
                    waiveResponse.status.message = "No Data Found";
                    waiveResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                waiveResponse.status.flag = ProcessStatus.failed;
                waiveResponse.status.code = APIStatus.exception;
                waiveResponse.status.message = ex.Message;
            }
            return waiveResponse;
        }
        public WaiverResponse GetWaiverDetailsForApproval(WaiverRequest _waiveRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            WaiverResponse waiveResponse = new WaiverResponse();
            try
            {
                //string query = "select t.WAIVE_ID,t.application_id,t.loan_id LOAN_ID, " +
                //               " t.wiver_amt WAIVER_AMOUNT, to_char(t.tra_dt,'dd/MM/yyyy') ReceivableDate, " +
                //               " t.descr Descr,t.STATUS,t.CHARGES,t.DUE_AMOUNT ,t.OVERDUE_AMOUNT,t.TAX_AMOUNT,T.TAX_WAIVED_AMT,  " +
                //               " t.CHARGE_CODE,r.reason_code,r.reason_name,fn_get_commonapplicationdtl(t.application_id,'ApplicationId','CUSTOMERNAME')  BusinessPartner, " +
                //               " t.ATTACHEMENT ," +
                //               " t.ATTACHEMENT_EXTENSION , "+
                //               " t.ATTACHEMENT_NAME , "+
                //               " t.ATTACHEMENT_TYPE, "+
                //               " to_char(t.VALUE_DATE,'dd/MM/yyyy')  VALUE_DATE , "+
                //               " ENTER_BY REQUESTED_BY , " +
                //               " fn_Get_UserDtl(ENTER_BY,'EMPNAME') REQUESTED_NAME , " +
                //               " ENTER_DATE REQUESTED_ON " +
                //               " from loan_waiver_dtl t, REASON_MASTER r where t.firm_id = '" + _waiveRequest.FIRM_ID +"' and t.branch_id = '" + _waiveRequest.BRANCH_ID + "' and t.application_id = '" + _waiveRequest.Application_ID + "' and t.status = 1  and t.REASON_CODE= r.reason_code and r.reason_id=1";
                string query = "select t.WAIVE_ID,t.application_id,t.loan_id LOAN_ID, " +
                                    " t.wiver_amt WAIVER_AMOUNT, to_char(t.tra_dt, 'dd/MM/yyyy') ReceivableDate, " +
                                    " t.descr Descr, t.STATUS,t.CHARGES,t.DUE_AMOUNT ,t.OVERDUE_AMOUNT,t.TAX_AMOUNT,T.TAX_WAIVED_AMT, " +
                                    " t.CHARGE_CODE,r.reason_code,r.reason_name," +
                                    " lms_los.fn_pl_get_commonapplicationdtl(t.application_id, 'ApplicationId', 'CUSTOMERNAME')  BusinessPartner, " +
                                    " t.ATTACHEMENT ,t.ATTACHEMENT_EXTENSION ,  t.ATTACHEMENT_NAME , t.ATTACHEMENT_TYPE, " +
                                    " to_char(t.VALUE_DATE, 'dd/MM/yyyy')  VALUE_DATE , " +
                                    " ENTER_BY REQUESTED_BY, " +
                                    " lms_los.fn_pl_Get_UserDtl(ENTER_BY, 'EMPNAME') REQUESTED_NAME , " +
                                    " ENTER_DATE REQUESTED_ON from lms_los.pl_loan_waiver_dtl t left join lms_los.PL_REASON_MASTER r on t.REASON_CODE = r.reason_code and r.reason_id = 1 " +
                                    " where t.firm_id = '" + _waiveRequest.FIRM_ID + "' and t.branch_id = '" + _waiveRequest.BRANCH_ID + "' and t.application_id = '" + _waiveRequest.Application_ID + "' and t.status = 1 ";
                List<WaiverProperties> waiveList = objDbConnectionHandler.GetRecords<WaiverProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (waiveList.Count() > 0)
                {
                    waiveResponse.waiveList = waiveList;
                    waiveResponse.status.code = APIStatus.success;
                    waiveResponse.status.flag = ProcessStatus.success;
                    waiveResponse.status.message = "Success";
                }
                else
                {
                    waiveResponse.status.code = APIStatus.no_Data_Found;
                    waiveResponse.status.message = "No Data Found";
                    waiveResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                waiveResponse.status.flag = ProcessStatus.failed;
                waiveResponse.status.code = APIStatus.exception;
                waiveResponse.status.message = ex.Message;
            }
            return waiveResponse;
        }
        public WaiverResponse AddWaiverPayment(WaiverPaymentRequest _waiveRequest)
        {
            WaiverResponse WaiveResponse = new WaiverResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {

                string strings;
                int strings1;
                for (int i = 0; i < _waiveRequest.waivedataList.Count; i++)
                {
                    string query = "select USERID from lms_los.pl_loan_waiver_dtl where APPLICATION_ID=" + _waiveRequest.waivedataList[i].Application_ID + " and WAIVE_ID=" + _waiveRequest.waivedataList[i].WAIVE_ID;
                    object enterby = objDbConnectionHandler.ExecuteScalar<object>(query, DbConnectionHandler.SQLMode.Query, null);
                    if (enterby.ToString() == _waiveRequest.waivedataList[i].USER_ID)
                    {
                        WaiveResponse.status.code = APIStatus.failed;
                        WaiveResponse.status.message = "Maker and Author should not be same";
                        WaiveResponse.status.flag = ProcessStatus.failed;
                        return WaiveResponse;
                    }
                    DynamicParameters param1 = new DynamicParameters();
                    param1.Add("Firm", _waiveRequest.waivedataList[i].FIRM_ID, DbType.Int32, ParameterDirection.Input, 4);
                    param1.Add("branchID", _waiveRequest.waivedataList[i].BRANCH_ID, DbType.Int32, ParameterDirection.Input, 6);
                    param1.Add("userid", _waiveRequest.waivedataList[i].USER_ID, DbType.Int32, ParameterDirection.Input, 8);
                    param1.Add("ApplicnID", _waiveRequest.waivedataList[i].Application_ID, DbType.Int32, ParameterDirection.Input, 10);
                    param1.Add("stat", _waiveRequest.waivedataList[i].STATUS_ID, DbType.Int32, ParameterDirection.Input);
                    param1.Add("WAIVEID", _waiveRequest.waivedataList[i].WAIVE_ID, DbType.Int32, ParameterDirection.Input);
                    param1.Add("ReasonCode", _waiveRequest.waivedataList[i].ReasonCode, DbType.String, ParameterDirection.Input);
                    param1.Add("ErrorStatus", null, DbType.Int32, ParameterDirection.Output, 4);
                    param1.Add("ErrorMessage", null, DbType.String, ParameterDirection.Output, 4000);

                    objDbConnectionHandler.ExecuteNonQuery("lms_los.Sp_pl_loan_Waiver_Payment", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                    strings = param1.Get<string>("ErrorMessage").ToString();
                    strings1 = param1.Get<int>("ErrorStatus");
                    WaiveResponse.outputMessage = Convert.ToString(strings);
                    WaiveResponse.outputFlag = Convert.ToInt32(strings1);
                    if (WaiveResponse.outputFlag == 1)
                    {

                        WaiveResponse.status.code = APIStatus.success;
                        WaiveResponse.status.flag = ProcessStatus.success;
                        WaiveResponse.status.message = Convert.ToString(strings);

                    }
                    else
                    {
                        WaiveResponse.status.code = APIStatus.failed;
                        WaiveResponse.status.message = "Failed";
                        WaiveResponse.status.flag = ProcessStatus.failed;
                    }
                }

            }
            catch (Exception ex)
            {
                WaiveResponse.status.flag = ProcessStatus.failed;
                WaiveResponse.status.code = APIStatus.exception;
                WaiveResponse.status.message = ex.Message;
            }
            return WaiveResponse;
        }
        public WaiverResponse GetWaiverBranchList(WaiverBranchRequest _waiveRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            WaiverResponse waiveResponse = new WaiverResponse();
            try
            {
                string query = "select -1 branch_id,'-- Select Branch --' branch_name from dual Union all select distinct b.branch_id, b.branch_name  from lms_los.pl_loan_waiver_dtl a, lms_los.branch_master b where a.firm_id = " + _waiveRequest.FIRM_ID + " and a.branch_id = b.branch_id and a.approvedby is null order by branch_name";
                List<BranchMasterProperties> branchList = objDbConnectionHandler.GetRecords<BranchMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (branchList.Count() > 0)
                {
                    waiveResponse.branchList = branchList;
                    waiveResponse.status.code = APIStatus.success;
                    waiveResponse.status.message = "Success";
                    waiveResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    waiveResponse.status.code = APIStatus.no_Data_Found;
                    waiveResponse.status.message = "No Data Found";
                    waiveResponse.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                waiveResponse.status.flag = ProcessStatus.failed;
                waiveResponse.status.code = APIStatus.exception;
                waiveResponse.status.message = ex.Message;
            }
            return waiveResponse;
        }
        public WaiverPostResponse PostWaiverDetails(waiverpostRequest _waiveRequest)
        {
            WaiverPostResponse WaiveResponse = new WaiverPostResponse();
            objDbConnectionHandler = new DbConnectionHandler();
            try
            {
                string strings;
                int strings1;

                for (int i = 0; i < _waiveRequest.waivedataList.Count(); i++)
                {
                    if (_waiveRequest.waivedataList[i].Waiveamount > 0)
                    {


                        DynamicParameters param1 = new DynamicParameters();
                        param1.Add("FirmID", _waiveRequest.FirmID, DbType.Int32, ParameterDirection.Input, 4);
                        param1.Add("BranchID", _waiveRequest.BranchID, DbType.Int32, ParameterDirection.Input, 6);
                        param1.Add("UserID", _waiveRequest.UserID, DbType.String, ParameterDirection.Input, 8);
                        param1.Add("WaiveData", _waiveRequest.waivedataList[i].WaiveData, DbType.String, ParameterDirection.Input, 500);
                        param1.Add("OutputMessage", null, DbType.String, ParameterDirection.Output, 4000);

                        objDbConnectionHandler.ExecuteNonQuery("lms_los.Sp_pl_Loan_Waiver", DbConnectionHandler.SQLMode.StoredProcedure, param1);
                        strings = param1.Get<string>("OutputMessage").ToString();
                        WaiveResponse.outputMessage = Convert.ToString(strings);
                        string[] data = strings.Split("^");
                        if (data[1].ToString() == "1")
                        {
                            if (_waiveRequest.ATTACHEMENT != null)
                            {
                                List<string> CMD = new List<string>();
                                DynamicParameters[] dynamicParameterList = new DynamicParameters[1];
                                DynamicParameters dynamicParameters = new DynamicParameters();
                                dynamicParameters.Add("image", Convert.FromBase64String(_waiveRequest.ATTACHEMENT), DbType.Binary, ParameterDirection.Input);
                                CMD.Add("update lms_los.PL_LOAN_WAIVER_DTL set ATTACHEMENT =:image ,ATTACHEMENT_EXTENSION= '" + _waiveRequest.attachement_ext + "', ATTACHEMENT_NAME= '" + _waiveRequest.attachement_name + "', ATTACHEMENT_TYPE= '" + _waiveRequest.attachement_type + "' where WAIVE_ID ='" + data[2] + "'");
                                dynamicParameterList[0] = dynamicParameters;
                                int result = objDbConnectionHandler.ExecuteNonQuery(CMD.ToArray(), DbConnectionHandler.SQLMode.Query, dynamicParameterList);
                            }

                            WaiveResponse.status.code = APIStatus.success;
                            WaiveResponse.status.message = "Waiver details Saved Successfully";
                            WaiveResponse.status.flag = ProcessStatus.success;


                        }
                        else
                        {
                            WaiveResponse.status.code = APIStatus.failed;
                            WaiveResponse.status.message = "Failed";
                            WaiveResponse.status.flag = ProcessStatus.failed;
                        }


                    }
                }

            }


            catch (Exception ex)
            {
                WaiveResponse.status.flag = ProcessStatus.failed;
                WaiveResponse.status.code = APIStatus.exception;
                WaiveResponse.status.message = ex.Message;
            }
            return WaiveResponse;
        }
        public ReasonResponse GetCommonReason(CommonReasonRequest reasonRequest)
        {
            objDbConnectionHandler = new DbConnectionHandler();
            ReasonResponse response = new ReasonResponse();
            try
            {
                string query = "select * from lms_los.reason_master t  where firmid = '" + reasonRequest.FIRM_ID + "' and PRODUCT_ID = " + reasonRequest.PRODUCT_ID + " and reason_id=" + reasonRequest.ReasonId;
                List<CommonReasonProperties> reasonList = objDbConnectionHandler.GetRecords<CommonReasonProperties>(query, DbConnectionHandler.SQLMode.Query, null);

                if (reasonList.Count() > 0)
                {
                    response.reasonlist = reasonList;
                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "No Data Found";
                    response.status.flag = ProcessStatus.failed;
                }
            }
            catch (Exception ex)
            {
                response.status.flag = ProcessStatus.failed;
                response.status.code = APIStatus.exception;
                response.status.message = ex.Message;
            }
            return response;
        }

    }
}
