using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.Extensions.Options;

namespace Cloud_media_gallery.Services.Storage
{
    public class AzureBlobMediaStorage : IMediaStorage
    {
        private readonly StorageOptions _opt;
        private readonly BlobContainerClient _container;

        public AzureBlobMediaStorage(IOptions<StorageOptions> opt)
        {
            _opt = opt.Value;
            _container = new BlobContainerClient(_opt.Azure.ConnectionString, _opt.Azure.Container);
            _container.CreateIfNotExists(PublicAccessType.None);
        }

        public async Task<UploadResult> UploadAsync(Stream stream, string storageKey, string contentType, CancellationToken ct)
        {
            var blob = _container.GetBlobClient(storageKey);

            await blob.UploadAsync(stream, new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            }, ct);

            return new UploadResult(storageKey, GetAccessUrl(storageKey));
        }

        public async Task DeleteAsync(string storageKey, CancellationToken ct)
        {
            var blob = _container.GetBlobClient(storageKey);
            await blob.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: ct);
        }

        public string GetAccessUrl(string storageKey)
        {
            var blob = _container.GetBlobClient(storageKey);


            if (!blob.CanGenerateSasUri) return blob.Uri.ToString();

            var sas = new BlobSasBuilder
            {
                BlobContainerName = _container.Name,
                BlobName = storageKey,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(15)
            };
            sas.SetPermissions(BlobSasPermissions.Read);

            return blob.GenerateSasUri(sas).ToString();
        }
    }
}
