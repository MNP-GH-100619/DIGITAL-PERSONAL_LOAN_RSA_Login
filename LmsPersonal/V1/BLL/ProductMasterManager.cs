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
    public class ProductMasterManager
    {
        DbConnectionHandler objDbConnectionHandler = new DbConnectionHandler();
        public ProductMasterResponse GetProducts(int flag, FirmRequest1 _firmRequest)
        {
            ProductMasterResponse productMasterResponse = new ProductMasterResponse();
            string query = string.Empty;
            List<CommonMasterProperties1> securityList = new List<CommonMasterProperties1>();
            List<CommonMasterProperties1> sanctionTypeList = new List<CommonMasterProperties1>();
            List<CommonMasterProperties1> productTypeList = new List<CommonMasterProperties1>();
            List<CommonMasterProperties1> statusList = new List<CommonMasterProperties1>();
            try
            {
                if (flag == 1)
                    query = "select PRODUCT_ID,PRODUCT_NAME from product_master where (status_id = 1 or status_id = 3) and firm_ID = " + _firmRequest.FIRM_ID + " order by PRODUCT_NAME";
                else
                {
                    query = "select t1.PRODUCT_ID,t1.PRODUCT_NAME,t1.PRODUCT_CODE,t1.PRODUCT_DESC,t1.PRODUCT_TYPE_ID,t1.LOAN_SANCTION_TYPE_ID,t1.SECURITY_TYPE_ID,t1.STATUS_ID,case t1.status_id when 1 then 'Active' when 3 then 'Active' else 'InActive' end as IS_ACTIVE,t2.COMMON_DATA_NAME as PRODUCT_TYPE,t3.COMMON_DATA_NAME as LOAN_SANCTION_TYPE,t4.COMMON_DATA_NAME as SECURITY_TYPE from product_master t1,common_master t2,common_master t3,common_master t4 where t1.product_type_ID = t2.COMMON_DATA_ID and t1.LOAN_SANCTION_TYPE_ID = t3.COMMON_DATA_ID and t1.SECURITY_TYPE_ID = t4.COMMON_DATA_ID  and t1.firm_ID = " + _firmRequest.FIRM_ID + " order by t1.PRODUCT_NAME";
                    GeneralManager1 generalManager = new GeneralManager1();
                    CommonMasterRequest1 commonMasterRequest = new CommonMasterRequest1();
                    commonMasterRequest = new CommonMasterRequest1();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 6;
                    statusList = generalManager.GetCommonMasterData1(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest1();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 2;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    productTypeList = generalManager.GetCommonMasterData1(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest1();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 3;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    sanctionTypeList = generalManager.GetCommonMasterData1(commonMasterRequest).commonDataList;

                    commonMasterRequest = new CommonMasterRequest1();
                    commonMasterRequest.COMMON_DATA_TYPE_ID = 4;
                    commonMasterRequest.FIRM_ID = _firmRequest.FIRM_ID;
                    securityList = generalManager.GetCommonMasterData1(commonMasterRequest).commonDataList;
                }
                List<ProductMasterProperties> productList = objDbConnectionHandler.GetRecords<ProductMasterProperties>(query, DbConnectionHandler.SQLMode.Query, null);
                if (productList.Count() > 0 || securityList.Count() > 0 || sanctionTypeList.Count() > 0 || productTypeList.Count() > 0 || statusList.Count() > 0)
                {
                    productMasterResponse.statusList = statusList;
                    productMasterResponse.productList = productList;
                    productMasterResponse.loanSanctionTypeList = sanctionTypeList;
                    productMasterResponse.productTypeList = productTypeList;
                    productMasterResponse.securityTypeList = securityList;
                    productMasterResponse.status.code = APIStatus.success;
                    productMasterResponse.status.message = "Success";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
                else
                {
                    productMasterResponse.status.code = APIStatus.no_Data_Found;
                    productMasterResponse.status.message = "No Data Found";
                    productMasterResponse.status.flag = ProcessStatus.success;
                }
            }
            catch (Exception ex)
            {
                productMasterResponse.status.flag = ProcessStatus.failed;
                productMasterResponse.status.code = APIStatus.exception;
                productMasterResponse.status.message = ex.Message;
            }
            return productMasterResponse;
        }
    }
}
