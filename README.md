# CloudFileStore
A .NET (Core) multi-cloud file storage library (S3, Google Cloud buckets, Azure blobs).

[![NuGet](https://img.shields.io/nuget/v/CloudFileStore.svg)](https://www.nuget.org/packages/CloudFileStore/)  

## About

CloudFileStore is a .NET Core library to try to unify or speed up file management when you're talking to multiple cloud providers. You know...ones apart from AWS! It's designed just for file storage: S3, Google Cloud, Azure Blobs and hopefully more as it develops.

It's not intended to cover every scenario each SDK offers, for example it won't give you metadata. It also bundles every file storage SDK of every cloud provider - it's designed this way (for now at least) on purpose, for applications that need multi-cloud file operations. So in terms of extra DLLs and file size, it's fairly hefty.

A project that currently uses it is [Letmein](https://github.com/yetanotherchris/letmein).

## Usage

Right now, the library only supports text file loading and saving, but it will grow over time. Contributions are welcome, all that is asked is you follow the [.NET framework guidelines](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/inside-a-program/coding-conventions) e.g. implicit typed local variables.

```
var config = new S3Configuration()
{
    BucketName = "some bucket",
    SecretKey = "secret key",
    AccessKey = "access key",
    Region = "eu-west-1"
};
var provider = new S3StorageProvider(config);
await provider.SaveTextFileAsync("myfile.txt", "content here");

string content = await provider.LoadTextFileAsync("myfile.txt");
```

Full examples can be found in the [integration tests](https://github.com/yetanotherchris/CloudFileStore/tree/master/src/CloudFileStore.Tests/Integration).

## Provider Setup

### AWS S3
1. Create an S3 bucket.
2. In IAM, create a user with `s3:*` permissions on `arn:aws:s3:::<bucket>` and `arn:aws:s3:::<bucket>/*`, then generate an access key + secret key (or omit them to use `~/.aws/credentials`).
```csharp
var provider = new S3StorageProvider(new S3Configuration
{
    BucketName = "my-bucket",
    AccessKey = "access-key",
    SecretKey = "secret-key",
    Region = "eu-west-1"
});
```

### Azure Blob Storage
1. Create a Storage Account and a Blob container (**Data storage → Containers → + Container**).
2. Copy a connection string from **Security + networking → Access keys**.
```csharp
var provider = new AzureBlobStorageProvider(new AzureBlobConfiguration
{
    ContainerName = "my-container",
    ConnectionString = "DefaultEndpointsProtocol=https;..."
});
```

### Google Cloud Storage
1. In **IAM & Admin → Service Accounts**, create a service account with the **Storage Admin** role and create/download a JSON key.
2. Create a bucket under **Cloud Storage → Buckets** (and grant the service account **Storage Admin** on it if not inherited).
3. Bind the downloaded JSON key into `GoogleCloudConfiguration` and set `BucketName`:
```csharp
var config = JsonSerializer.Deserialize<GoogleCloudConfiguration>(File.ReadAllText("google.json"));
config.BucketName = "my-bucket";
var provider = new GoogleCloudStorageProvider(config);
```
