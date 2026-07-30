using LMSAPIGen.V1.Models.Request;
using LMSAPIGen.V1.Models.Response;
using LMSAPIGen.V1.Utilities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace LMSAPIGen.V1.Controllers
{
    [TokenValidator]
    [Route("api/v1/SignzyAPI")]
    [ApiController]
    public class SignzyAPIController: Controller
    {
        GeneralUtility generalUtility = new GeneralUtility();
        AppConfiguration appConfiguration = new AppConfiguration();
        private string authHeader;

        [HttpPost("SignzyLogin")]
        public ActionResult<SignzyloginAPIResponse> Post([FromBody]SignzyloginApiRequest Request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.signzyapiurl + "/v2/patrons/login";
                SignzyloginAPIResponse response = generalUtility.InvokePostHttpClient<SignzyloginAPIResponse, SignzyloginApiRequest>(Request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("IdentitiesFlow")]
        public ActionResult<IdentitiesFlowResponse> IdentitiesFlow([FromBody]IdentitiesFlowRequest flRequest,string userid/*,string token*/)
        {
            if (ModelState.IsValid)
            {
                if (Request.Headers.TryGetValue("Authorization", out StringValues authToken))
                {
                    authHeader = authToken.First();
                }
                else
                {
                    return StatusCode(403);
                }
                string Uri = appConfiguration.signzyapiurl + "v2/patrons/"+ userid +"/identities";
                IdentitiesFlowResponse response = generalUtility.InvokePostHttpClienttoken<IdentitiesFlowResponse, IdentitiesFlowRequest>(flRequest, Uri, authHeader);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }

        [HttpPost("PANAadharLink")]
        public ActionResult<SignzyAadharPANResponse> PANAadharLink([FromBody]SignzyAadharPANRequest Request)
        {
            if (ModelState.IsValid)
            {
                string token = Request.accessToken;
                string Uri = appConfiguration.signzyapiurl + "v2/snoops";
                SignzyAadharPANResponse response = generalUtility.InvokePostHttpClient<SignzyAadharPANResponse, SignzyAadharPANRequest>(Request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("ImageUpload")]
        public ActionResult<ImageUploadResponse> ImageUpload(IFormFile file, [FromForm] string ttl)
        {
            ImageUploadResponse imageUploadResponse = new ImageUploadResponse();
            if (ModelState.IsValid)
            {                        
                HttpResponseMessage _response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
                string Uri = appConfiguration.signzyuploadapiurl + "files/upload";
                MemoryStream memoryStream = new MemoryStream();
                var form = new MultipartFormDataContent();
                using (var httpClient = new HttpClient())
                {
                    
                    var multipartContent = new MultipartFormDataContent();
                    var fileContent = new ByteArrayContent(GetFileArray(file));                  
                    fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(file.ContentType);                   
                    multipartContent.Add(fileContent, "file", file.FileName);
                    multipartContent.Add(new StringContent(ttl), name: "ttl");
                    var _response1 = httpClient.PostAsync(Uri, multipartContent).Result;
                    string jsonResponse = _response1.Content.ReadAsStringAsync().Result.ToString();
                    imageUploadResponse = JsonConvert.DeserializeObject<ImageUploadResponse>(jsonResponse);                   

                }

                return Ok(imageUploadResponse);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        public static byte[] GetFileArray(IFormFile file)
        {
            using (var ms = new MemoryStream())
            {
                file.CopyTo(ms);
                return ms.ToArray();
            }
        }
        //[HttpPost("ImageUpload")]
        //public ActionResult<ImageUploadResponse> ImageUpload(IFormFile file, string ttl)
        //{
        //    ImageUploadResponse imageUploadResponse = new ImageUploadResponse();
        //    if (ModelState.IsValid)
        //    {
        //        //ImageUploadRequest imageUploadRequest = new ImageUploadRequest() {
        //        //    file = file,
        //        //    ttl = ttl

        //        //};               
        //        HttpResponseMessage _response = new HttpResponseMessage() { StatusCode = HttpStatusCode.BadRequest };
        //        string Uri = appConfiguration.signzyuploadapiurl + "files/upload";
        //        MemoryStream memoryStream = new MemoryStream();
        //        using (var httpClient = new HttpClient())
        //        {
        //            httpClient.DefaultRequestHeaders.Clear();
        //            using (var multipartFormContent = new MultipartFormDataContent())
        //            {

        //                file.CopyToAsync(memoryStream);                       
        //                multipartFormContent.Add(new StringContent("12 hrs"), name: "ttl");
        //                var bytes = memoryStream.ToArray();
        //                var byteArrayContent = new ByteArrayContent(bytes);
        //                int count = 0;
        //                while (count < 5)
        //                {
        //                    if (bytes.Length > 0)
        //                    {
        //                        count = 5;
        //                        new ErrorLog().writeLog("name:" + file.Name);
        //                        new ErrorLog().writeLog("fileName:" + file.FileName);
        //                        new ErrorLog().writeLog("byteArrayContent:" + bytes.Length);                               
        //                        multipartFormContent.Add(byteArrayContent, name: file.Name, fileName: file.FileName);
        //                        var _response1 = httpClient.PostAsync(Uri, multipartFormContent).Result;                                
        //                        new ErrorLog().writeLog("_response1" + _response1);

        //                        string jsonResponse = _response1.Content.ReadAsStringAsync().Result.ToString();
        //                        new ErrorLog().writeLog("jsonResponse" + jsonResponse);


        //                        imageUploadResponse = JsonConvert.DeserializeObject<ImageUploadResponse>(jsonResponse);
        //                        imageUploadResponse.file.filetype = file.ContentType;
        //                    }
        //                    else
        //                    {
        //                         file.CopyToAsync(memoryStream);
        //                         multipartFormContent.Add(new StringContent("12 hrs"), name: "ttl");
        //                         bytes = memoryStream.ToArray();
        //                         byteArrayContent = new ByteArrayContent(bytes);
        //                         count++;
        //                    }
        //                }


        //            }

        //        }

        //        return Ok(imageUploadResponse);
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState);
        //    }
        //}
        [HttpPost("ImageDownload")]
        public ActionResult<ImageDownloadResponse> ImageDownload([FromBody]ImageDownloadRequest request)
        {
            if (ModelState.IsValid)
            {
                string docid = request.id;
                string url = request.url;
                if (Request.Headers.TryGetValue("Authorization", out StringValues authToken))
                {
                    authHeader = authToken.First();
                }
                else
                {
                    return StatusCode(403);
                }
                string Uri = appConfiguration.signzyuploadapiurl + "/files/"+ docid + "/download/"+ url +"";
                ImageDownloadResponse response = generalUtility.InvokePostHttpClienttoken<ImageDownloadResponse, ImageDownloadRequest>(request, Uri,authHeader);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("PANExtraction")]
        public ActionResult<PANExtractionResponse> PANExtraction([FromBody]PANExtractionRequest request, string userid)
        {
            if (ModelState.IsValid)
            {
                if (Request.Headers.TryGetValue("Authorization", out StringValues authToken))
                {
                    authHeader = authToken.First();
                }
                else
                {
                    return StatusCode(403);
                }
                //string Uri = appConfiguration.signzyapiurl + "v2/snoops";
                string Uri = appConfiguration.signzyapiurl + "v2/patrons/" + userid + "/panv2";
                PANExtractionResponse response = generalUtility.InvokePostHttpClienttoken<PANExtractionResponse, PANExtractionRequest>(request, Uri, authHeader);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("AadharExtraction")]
        public ActionResult<AadharExtractionResponse> AadharExtraction([FromBody]AadharExtractionRequest request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.signzyapiurl + "v2/snoops";
                AadharExtractionResponse response = generalUtility.InvokePostHttpClient<AadharExtractionResponse, AadharExtractionRequest>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("NameMatch")]
        public ActionResult<NameMatchResponse> NameMatch([FromBody]NameMatchRequest request,string userid, string token)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.signzyapiurl + "v2/patrons/" + userid + "/matchers";
                NameMatchResponse response = generalUtility.InvokePostHttpClienttoken<NameMatchResponse, NameMatchRequest>(request, Uri,token);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("FaceMatch")]
        public ActionResult<FaceMatchResponse> FaceMatch([FromBody]FaceMatchRequest request, string userid)
        {
            if (ModelState.IsValid)
            {
                if (Request.Headers.TryGetValue("Authorization", out StringValues authToken))
                {
                    authHeader = authToken.First();
                }
                else
                {
                    return StatusCode(403);
                }
                string Uri = appConfiguration.signzyapiurl + "v2/patrons/" + userid + "/facematches";
                FaceMatchResponse response = generalUtility.InvokePostHttpClienttoken<FaceMatchResponse, FaceMatchRequest>(request, Uri, authHeader);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
        [HttpPost("MaskUID")]
        public ActionResult<MaskUIDResponse> MaskUID([FromBody]MaskUIDRequest request)
        {
            if (ModelState.IsValid)
            {
                string Uri = appConfiguration.signzyapiurl + "v2/snoops";
                MaskUIDResponse response = generalUtility.InvokePostHttpClient<MaskUIDResponse, MaskUIDRequest>(request, Uri);
                return Ok(response);
            }
            else
            {
                return BadRequest(ModelState);
            }
        }
    }
}
