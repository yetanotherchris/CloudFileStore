using CloudFileStore.GoogleCloud;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Configuration;
using System;
using Xunit.Abstractions;

namespace CloudFileStore.Tests.Integration
{
    public class GoogleCloudStorageProviderTests : ProviderTestsBase
    {
        private GoogleCloudConfiguration _googleConfiguration;

        public GoogleCloudStorageProviderTests(ITestOutputHelper outputHelper) : base(outputHelper)
        {
            _googleConfiguration = new GoogleCloudConfiguration();

            var configuration = GetConfiguration();
            IConfigurationSection section = configuration.GetSection("GoogleCloudConfiguration");
            section.Bind(_googleConfiguration);

            EnsureBucketExists();

            outputHelper.WriteLine($"Google bucket: {_googleConfiguration.BucketName}");
        }

        private void EnsureBucketExists()
        {
            if (string.IsNullOrEmpty(_googleConfiguration.ServiceUrl))
                return;

            string baseUri = _googleConfiguration.ServiceUrl.TrimEnd('/');
            if (!baseUri.EndsWith("/storage/v1", StringComparison.OrdinalIgnoreCase))
            {
                baseUri += "/storage/v1";
            }
            baseUri += "/";

            var client = new StorageClientBuilder
            {
                BaseUri = baseUri,
                UnauthenticatedAccess = true
            }.Build();

            try
            {
                client.CreateBucket("test-project", _googleConfiguration.BucketName);
            }
            catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.Conflict)
            {
                // Bucket already exists
            }
        }

        public override IStorageProvider CreateStorageProvider()
        {
            return new GoogleCloudStorageProvider(_googleConfiguration);
        }
    }
}