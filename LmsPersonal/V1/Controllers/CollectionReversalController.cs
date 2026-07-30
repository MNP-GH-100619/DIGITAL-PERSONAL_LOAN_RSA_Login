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
    [Route("api/v1/CollectionReversal")]
    public class CollectionReversalController : Controller
    {

        [HttpGet("getCollectionData")]
        public ActionResult<CollectionDResponse> Get([FromQuery]LoanDataRequest loanDataRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();
                return Ok(collectionReversalManager.GetCollectionData(loanDataRequest));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        public ActionResult<CollectionReversalResponse> Post([FromBody]CollectionReversalRequest collectionReversalRequest)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();

                return Ok(collectionReversalManager.CollectionReversalRequest(collectionReversalRequest));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("DocumentUpload")]
        public ActionResult<CollectionReversalDocUploadResponse> Post1([FromBody]collectionReversalDocUploadRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();

                return Ok(collectionReversalManager.upload(Request));

            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpGet("getCollectionReversalAttachment")]
        public ActionResult<GetCollectionReversalDocUploadResponse> Get([FromQuery]GetcollectionReversalDocUploadRequest Request)
        {
            if (ModelState.IsValid)
            {
                CollectionReversalManager collectionReversalManager = new CollectionReversalManager();
                return Ok(collectionReversalManager.GetCollectionReversalDocument(Request));
            }
            else
            {
                return BadRequest(ModelState);
            }
        }




    }
}
