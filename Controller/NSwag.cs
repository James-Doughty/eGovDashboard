using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using NSwag.Annotations;

namespace Controller
{
    [SwaggerIgnore]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class NSwag
    {
        [HttpGet("javascript")]
        public IActionResult GetJavaScriptFile()
        {
            // Replace the file path with the path to your JavaScript file
            string filePath = "Interceptor.js";

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);

            // Set the content type as "application/javascript"
            string contentType = "application/javascript";

            // Return the file as a FileContentResult
            return new FileContentResult(fileBytes, contentType);
        }
    }
}
