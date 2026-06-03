using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Newtonsoft.Json.Linq;

namespace MvcParcialAWSJor.Helpers
{
    public class HelperSecretsManager
    {
        private static string secretName = "secret-parcial-jor";
        private static string region = "us-east-2";

        public static async Task<string> GetStringConnectionAsync()
        {
            IAmazonSecretsManager client = new AmazonSecretsManagerClient(Amazon.RegionEndpoint.GetBySystemName(region));

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT"
            };

            GetSecretValueResponse response = await client.GetSecretValueAsync(request);
            JObject jObject = JObject.Parse(response.SecretString);

            return jObject["aws-mysql-connection"]?.ToString();
        }

        public static async Task<string> GetBucketNameAsync()
        {
            IAmazonSecretsManager client = new AmazonSecretsManagerClient(Amazon.RegionEndpoint.GetBySystemName(region));

            GetSecretValueRequest request = new GetSecretValueRequest
            {
                SecretId = secretName,
                VersionStage = "AWSCURRENT"
            };

            GetSecretValueResponse response = await client.GetSecretValueAsync(request);
            JObject jObject = JObject.Parse(response.SecretString);

            return jObject["aws-s3-bucket"]?.ToString();
        }
    }
}
