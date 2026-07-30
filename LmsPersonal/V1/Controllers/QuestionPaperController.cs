using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using LmsPersonal.V1.Models.Response;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.BLL;

namespace LmsPersonal.V1.Controllers
{
    //[Produces("application/json")]
    [Route("api/v1/QuestionPaper")]
    [ApiController]
    public class QuestionPaperController : Controller
    {
        [HttpGet]
        public ActionResult<QuestionPaperResponse> Post()
        {
            if (ModelState.IsValid)
            {
                QuestionManager questionManager = new QuestionManager();
                return Ok(questionManager.GetQuestionPaper());
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
