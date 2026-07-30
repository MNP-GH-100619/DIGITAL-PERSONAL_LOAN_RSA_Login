using DataAccessLibrary;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static GlobalValues.GlobalVariables;

namespace LmsPersonal.V1.BLL
{
    public class UpiCallBackManager
    {

        DbConnectionHandler obj = new DbConnectionHandler();

        public UpiResponse UpiCallBack(UpiRequest request)
        {
            UpiResponse response = new UpiResponse();

         

                try
                {
                    List<string> _CMD = new List<string>();
                    _CMD.Clear();

                    _CMD.Add("insert into CALLBACK_LOG(REQUESTID,SERVICE,ENCRYPTEDKEY,OAEPHASHINGALGORITHM,IV,ENCRYPTEDDATA,CLIENTINFO,OPTIONALPARAM) values('" + request.requestId + "','" + request.service +"',  '"+ request.encryptedKey + "', '"+request.oaepHashingAlgorithm + "','" + request.iv+ "','" + request.encryptedData+ "','" + request.clientInfo+ "','" + request.optionalParam+"')");
                    int result = obj.ExecuteNonQuery(_CMD.ToArray(), DbConnectionHandler.SQLMode.Query, null);
                    if (result > 0)
                    {
                      response.status.code = APIStatus.success;
                      response.status.message = "Success";
                      response.status.flag = ProcessStatus.success;
                    }
                     else
                     {
                       response.status.code = APIStatus.failed;
                       response.status.message = "Insertion Failed";
                       response.status.flag = ProcessStatus.failed;
                     }

                }
                catch (Exception ex)
                {
                  response.status.code = APIStatus.exception;
                  response.status.message = ex.Message;
                  response.status.flag = ProcessStatus.failed;
                }
                return response;

        }

    }
}
