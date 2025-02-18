// HostingPlatform.API/Services/AwsService.cs
using Amazon;
using Amazon.EC2;
using Amazon.EC2.Model;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HostingPlatform.API.Services
{
    public class AwsService
    {
        private readonly IAmazonEC2 _ec2Client;
        private readonly IAmazonS3 _s3Client;

        public AwsService(IConfiguration configuration)
        {
            var awsOptions = configuration.GetSection("AWS");
            var region = RegionEndpoint.GetBySystemName(awsOptions["Region"]);

            _ec2Client = new AmazonEC2Client(awsOptions["AccessKey"], awsOptions["SecretKey"], region);
            _s3Client = new AmazonS3Client(awsOptions["AccessKey"], awsOptions["SecretKey"], region);
        }

        // Lanza una instancia EC2 de prueba (usa una AMI válida para tu región)
        public async Task<Instance> LaunchEC2InstanceAsync()
        {
            var runRequest = new RunInstancesRequest
            {
                ImageId = "ami-07a64b147d3500b6a", // Reemplaza con una AMI válida (Amazon Linux 2, por ejemplo)
                InstanceType = InstanceType.T2Micro,
                MinCount = 1,
                MaxCount = 1,
                KeyName = "AwsService.cs", // Asegúrate de tener un key pair creado en AWS
                SecurityGroupIds = new System.Collections.Generic.List<string> { "sg-02b0b7ad0188f6f24" } // Reemplaza con tu grupo de seguridad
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

        // Sube un archivo a S3
        public async Task<string> UploadFileToS3Async(string bucketName, string key, Stream fileStream)
        {
            var putRequest = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = key,
                InputStream = fileStream,
                CannedACL = S3CannedACL.Private
            };

            var response = await _s3Client.PutObjectAsync(putRequest);
            return response.ETag;
        }
    }
}
