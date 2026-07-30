using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LMSAPI.V1.Models.Response;
using DataAccessLibrary;
using Dapper;
using Microsoft.Extensions.Configuration;
using LMSAPI.V1.Models.Properties;
using static GlobalValues.GlobalVariables;
using LMSAPI.V1.Models.Request;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using LmsPersonal.V1.Utilities;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Properties;
namespace LmsPersonal.V1.BLL
{
    public class QuestionManager
    {
        DbConnectionHandler dbConnectionHandler = new DbConnectionHandler();
        public QuestionPaperResponse GetQuestionPaper()
        {
            //objDbConnectionHandler = new DbConnectionHandler();
            QuestionPaperResponse response = new QuestionPaperResponse();
            List<QuestionPaperProperties> questionPaperList = new List<QuestionPaperProperties>();
            try
            {

                string query = "select t.question_id,t.question from lms_los.pl_questions_master t where t.status_id=1";
                response.questionPaperList = dbConnectionHandler.GetRecords<QuestionPaperProperties>(query, DbConnectionHandler.SQLMode.Query, null).ToList();
                if (response.questionPaperList.Count > 0)
                {

                    response.status.code = APIStatus.success;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }
                else
                {
                    response.status.code = APIStatus.no_Data_Found;
                    response.status.message = "Success";
                    response.status.flag = ProcessStatus.success;
                }

            }
            catch (Exception ex)
            {
                response.status.code = APIStatus.success;
                response.status.message = "Success";
                response.status.flag = ProcessStatus.success;
            }
            return response;
        }
    }
}
