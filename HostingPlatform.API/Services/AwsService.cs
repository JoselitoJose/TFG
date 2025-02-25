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
