using Amazon.S3;
using Amazon.S3.Transfer;

namespace MvcParcialAWSJor.Helpers
{
    public class HelperS3
    {
        private readonly string _bucketName;
        private readonly IAmazonS3 _s3Client;

        public HelperS3(string bucketName)
        {
            _bucketName = bucketName;
            _s3Client = new AmazonS3Client(Amazon.RegionEndpoint.USEast2);
        }

        public async Task UploadImageAsync(Stream imageStream, string imageName)
        {
            using (var fileTransferUtility = new TransferUtility(_s3Client))
            {
                var uploadRequest = new TransferUtilityUploadRequest
                {
                    InputStream = imageStream,
                    Key = imageName,
                    BucketName = _bucketName,
                    ContentType = "image/jpeg"
                };

                await fileTransferUtility.UploadAsync(uploadRequest);
            }
        }
    }
}
