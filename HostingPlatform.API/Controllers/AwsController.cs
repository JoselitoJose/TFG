// HostingPlatform.API/Controllers/AwsController.cs
using HostingPlatform.API.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using HostingPlatform.API.Models;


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


        // Endpoint para lanzar una instancia
        [HttpPost("launch")]
        public async Task<IActionResult> LaunchInstance()
        {
            try
            {
                var instance = await _awsService.LaunchEC2InstanceAsync();
                return Ok(new { Message = "Instancia lanzada exitosamente", Instance = instance });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        // Endpoint para detener la instancia
        [HttpPost("stop")]
        public async Task<IActionResult> StopInstance([FromBody] InstanceActionRequest request)
        {
            try
            {
                var response = await _awsService.StopEC2InstanceAsync(request.InstanceId);
                return Ok(new { Message = "Instancia detenida exitosamente", Response = response });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }

        // Endpoint para terminar la instancia
        [HttpPost("terminate")]
        public async Task<IActionResult> TerminateInstance([FromBody] InstanceActionRequest request)
        {
            try
            {
                var response = await _awsService.TerminateEC2InstanceAsync(request.InstanceId);
                return Ok(new { Message = "Instancia terminada exitosamente", Response = response });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
        }



        // Endpoint para listar las instancias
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
