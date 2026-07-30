using LmsPersonal.V1.BLL;
using LmsPersonal.V1.Models.Request;
using LmsPersonal.V1.Models.Response;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LmsPersonal.V1.Controllers
{
    [Produces("application/json")]
    [Route("api/v1/DueDateChange")]
    public class DueDateChangeController : Controller
    {
        [HttpGet("getEMIDay")]
        public ActionResult<DueDateChangeResponse> Get([FromQuery]EMIDayGetRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetEMIDay(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DueDateChangeGapDaysInterestDate")]
        public ActionResult<DueDateChangeGapDaysInterestResponse> DueDateChangeGapDaysInterestDate([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangeGapDaysInterestDate(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }




        [HttpGet("DueDateChangeGetApproval")]
        public ActionResult<DueDateChangeGetApprovalResponse> DueDateChangeGetApproval([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.DueDateChangeGetApproval(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }





        [HttpGet("GetDueDateChangeCancelApproval")]
        public ActionResult<DueDateChangeGetApprovalResponse> GetDueDateChangeCancelApproval([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetDueDateChangeCancelApproval(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }



        [HttpGet("GetDueDateChangeCancelRequest")]
        public ActionResult<DueDateChangeGetApprovalResponse> GetDueDateChangeCancelRequest([FromQuery]DueDateChangeGetApprovalRequest eMIDayGetRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.GetDueDateChangeCancelRequest(eMIDayGetRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DueDateChangeGapDaysInterest")]
        public ActionResult<DueDateChangeGapDaysResponse> DueDateChangeGapDaysInterest([FromBody]DueDateChangeGapDaysRequest dueDateChangeRequest)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangeGapDaysInterest(dueDateChangeRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }


        [HttpPost("DueDateChangePost")]
        public ActionResult<DueDateChangePostResponse> DueDateChangePost([FromBody]DueDateChangePostRequest request)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();

                return Ok(dueDateChangeManager.DueDateChangePost(request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("GetSchemid")]
        public ActionResult<SchemeidResponse> GetSchemeid([FromQuery]SchemeidRequest Request)
        {
            if (ModelState.IsValid)
            {
                DueDateChangeManager dueDateChangeManager = new DueDateChangeManager();
                return Ok(dueDateChangeManager.Getscemeid(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }


    }
}
