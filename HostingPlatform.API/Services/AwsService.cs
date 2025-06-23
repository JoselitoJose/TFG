// HostingPlatform.API/Services/AwsService.cs
using Amazon;
using Amazon.EC2;
using Amazon.EC2.Model;
using Amazon.S3;
using Amazon.S3.Model;
using HostingPlatform.API.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace HostingPlatform.API.Services
{
    public class AwsService
    {
        private readonly IAmazonEC2 _ec2Client;
        private readonly IAmazonS3 _s3Client;
        private readonly string _bucket;

        public AwsService(IConfiguration configuration)
        {
            var awsOptions = configuration.GetSection("AWS");
            var region = RegionEndpoint.GetBySystemName(awsOptions["Region"]);
            _bucket = awsOptions["S3BucketName"];

            _ec2Client = new AmazonEC2Client(awsOptions["AccessKey"], awsOptions["SecretKey"], region);
            _s3Client = new AmazonS3Client(awsOptions["AccessKey"], awsOptions["SecretKey"], region);
        }




        // Metodo para lanzar una instancia EC2 de prueba (usar una AMI válida para mi región, en este caso he usado amazon linux 2)
        public async Task<Instance> LaunchEC2InstanceAsync()
        {
            var runRequest = new RunInstancesRequest
            {
                ImageId = "ami-03c2970bdb10a9e99", // AMI válida (Amazon Linux 2, por ejemplo)
                InstanceType = InstanceType.T3Micro,
                MinCount = 1,
                MaxCount = 1,
                KeyName = "AwsService.cs", // key pair creado en AWS (EC2)
                SecurityGroupIds = new System.Collections.Generic.List<string> { "sg-0b8092d2e117bd705" } // Reemplaza con tu grupo de seguridad
            };

            var runResponse = await _ec2Client.RunInstancesAsync(runRequest);
            return runResponse.Reservation.Instances.FirstOrDefault();
        }

        // Lista las instancias EC2
        public async Task<System.Collections.Generic.IEnumerable<Reservation>> ListEC2InstancesAsync()
        {
            var response = await _ec2Client.DescribeInstancesAsync(new DescribeInstancesRequest());
            return response.Reservations;
        }


        // PARAR instancias EC2
        public async Task<StopInstancesResponse> StopEC2InstanceAsync(string instanceId)
        {
            var stopRequest = new StopInstancesRequest
            {
                InstanceIds = new List<string> { instanceId }
            };

            var response = await _ec2Client.StopInstancesAsync(stopRequest);
            return response;
        }

        // TERMINAR instancias EC2
        public async Task<TerminateInstancesResponse> TerminateEC2InstanceAsync(string instanceId)
        {
            var terminateRequest = new TerminateInstancesRequest
            {
                InstanceIds = new List<string> { instanceId }
            };

            var response = await _ec2Client.TerminateInstancesAsync(terminateRequest);
            return response;
        }


        //////////////////////////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////////////////////////////

        // Método para crear una carpeta unica en S3 referente a un nuevo usuario
        public async Task CreateEmptyFolder(string prefix)
        {
            // Bucket donde guardarás todo
            string bucketName = "mi-proyecto-hosting-bucket";

            // S3 interpretará la clave terminada en "/" como carpeta vacía
            string key = prefix + "/";

            var putRequest = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                // Un objeto vacío. Podrías poner "ContentBody = string.Empty" o "InputStream = new MemoryStream()".
                ContentBody = string.Empty,
                ContentType = "application/x-directory" // opcional
            };

            await _s3Client.PutObjectAsync(putRequest);
        }


        // Método para subir un archivo a S3
        public async Task<string> UploadFileToS3Async(string bucketName, string key, Stream fileStream)
        {
            var putRequest = new PutObjectRequest
            {
                BucketName = bucketName,  //Aqui RECORDAR pasarle nombre del bucket
                Key = key,
                InputStream = fileStream,
                CannedACL = S3CannedACL.Private // O 'public-read' según lo necesite
            };

            var response = await _s3Client.PutObjectAsync(putRequest);
            return response.ETag;
        }

        // Método para listar archivos en un bucket (con un prefijo opcional)
        public async Task<List<S3Object>> ListFilesInBucketAsync(string bucketName, string prefix = "")
        {
            var request = new ListObjectsV2Request
            {
                BucketName = bucketName,
                Prefix = prefix
            };

            var response = await _s3Client.ListObjectsV2Async(request);
            return response.S3Objects;
        }

        // Método para eliminar un archivo de S3
        public async Task<bool> DeleteFileFromS3Async(string bucketName, string key)
        {
            var deleteRequest = new DeleteObjectRequest
            {
                BucketName = bucketName,
                Key = key
            };

            var response = await _s3Client.DeleteObjectAsync(deleteRequest);
            // Se puede verificar el código de estado HTTP para confirmar la eliminación
            return response.HttpStatusCode == System.Net.HttpStatusCode.NoContent || response.HttpStatusCode == System.Net.HttpStatusCode.OK;
        }


        // Método para subir un archivo a S3 usando el prefijo personal (S3Prefix) del usuario
        public async Task<string> UploadFileToS3ForUser(User user, string originalFileName, Stream fileStream)
        {
            // Define el bucket (puedes también configurarlo en appsettings.json)
            string bucketName = "mi-proyecto-hosting-bucket";

            // Construir la clave usando el S3Prefix del usuario y el nombre original del archivo
            string key = $"{user.S3Prefix}/{originalFileName}";

            var putRequest = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = fileStream,
                CannedACL = S3CannedACL.Private // O 'public-read' según tus necesidades
            };

            var response = await _s3Client.PutObjectAsync(putRequest);
            // Puedes comprobar response.HttpStatusCode si deseas más validaciones
            return key;
        }


        /// Copia un objeto dentro del mismo bucket.
        public async Task CopyObjectAsync(string bucketName, string sourceKey, string destKey)
        {
            var copyRequest = new CopyObjectRequest
            {
                SourceBucket = bucketName,
                SourceKey = sourceKey,
                DestinationBucket = bucketName,
                DestinationKey = destKey
            };
            await _s3Client.CopyObjectAsync(copyRequest);
        }
    

    //////////////////////////////////////////////////////////////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////////////////////////
    //////////////////////////////////////////////////////////////////////////////////////////////////////////

        
        // Crea la carpeta raíz del usuario en S3 y sube un index.html por defecto.
      public async Task CreateUserRootFolderAsync(string userPrefix)
        {
            // 1) crea el “folder object” vacío
            var folderKey = userPrefix.TrimEnd('/') + "/";
            await _s3Client.PutObjectAsync(new PutObjectRequest
            {
                BucketName = _bucket,
                Key = folderKey,
                ContentBody = string.Empty
            });

            // 2) sube el index.html por defecto
            string defaultHtml = @"
                <!DOCTYPE html>
                <html lang=""es"">
                <head>
                  <meta charset=""UTF-8"">
                  <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                  <title>Sitio en construcción</title>
                  <style>
                    body { font-family: Arial, sans-serif; text-align: center; padding: 100px; color: #333; }
                    h1 { font-size: 3em; margin-bottom: 0; }
                    p  { font-size: 1.2em; color: #666; }
                  </style>
                </head>
                <body>
                  <h1>Sitio en construcción</h1>
                  <p>Hola, tu sitio estará disponible muy pronto.<br>
                     Para ello, sube tus ficheros de tu pagina a tu directorio personal en el hosting </p>
                </body>
                </html>";

            var putIndex = new PutObjectRequest
            {
                BucketName = _bucket,
                Key = folderKey + "index.html",
                ContentType = "text/html; charset=UTF-8",
                ContentBody = defaultHtml
            };
            await _s3Client.PutObjectAsync(putIndex);
        }



        //////////////////////////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////////////////////////////
        //////////////////////////////////////////////////////////////////////////////////////////////////////////


        public async Task DeletePrefixAsync(string prefix)
        {
            var listReq = new ListObjectsV2Request { BucketName = _bucket, Prefix = prefix };
            ListObjectsV2Response list;
            do
            {
                list = await _s3Client.ListObjectsV2Async(listReq);
                if (list.S3Objects.Count == 0) break;

                var delete = new DeleteObjectsRequest
                {
                    BucketName = _bucket,
                    Objects = list.S3Objects
                                 .Select(o => new KeyVersion { Key = o.Key })
                                 .ToList()
                };
                await _s3Client.DeleteObjectsAsync(delete);

                listReq.ContinuationToken = list.NextContinuationToken;
            } while (list.IsTruncated);
        }



    }
}
