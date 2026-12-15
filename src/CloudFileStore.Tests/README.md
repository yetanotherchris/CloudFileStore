# Integration tests

The integration tests run entirely against local Docker emulators — no live cloud credentials are required:

- **AWS S3**: [moto](https://github.com/getmoto/moto) (`http://localhost:4566`)
- **Azure Blob Storage**: [Azurite](https://github.com/Azure/Azurite) (`http://127.0.0.1:10000`)
- **Google Cloud Storage**: [fake-gcs-server](https://github.com/fsouza/fake-gcs-server) (`http://localhost:4443`)

## Running the tests

```bash
cd src/CloudFileStore.Tests
docker compose up -d
dotnet test
docker compose down -v
```
