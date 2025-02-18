// HostingPlatform.API/Controllers/AwsController.cs
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace HostingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AwsController : ControllerBase
    {
        private readonly AwsService _awsService;

        public AwsController(AwsService awsService)
        {
            _awsService = awsService;
        }

        [HttpPost("launch")]
        public async Task<IActionResult> LaunchInstance()
        {
            try
            {
                var instance = await _awsService.LaunchEC2InstanceAsync();
                return Ok(new { Message = "Instancia lanzada exitosamente", Instance = instance });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        [HttpGet("instances")]
        public async Task<IActionResult> ListInstances()
        {
            try
            {
                var instances = await _awsService.ListEC2InstancesAsync();
                return Ok(new { Instances = instances });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        public class FileUploadRequest
        {
            public string Bucket { get; set; }
            public string Key { get; set; }
            public IFormFile File { get; set; }
        }



        // Ejemplo: Subir archivo a S3. Se espera que el cliente envíe el bucket, key y el archivo (aquí lo he puesto simplificado)
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile([FromForm] FileUploadRequest request)
        {
            try
            {
                using var stream = request.File.OpenReadStream();
                var etag = await _awsService.UploadFileToS3Async(request.Bucket, request.Key, stream);
                return Ok(new { Message = "Archivo subido", ETag = etag });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }


    }
}
