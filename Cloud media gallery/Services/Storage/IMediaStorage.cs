namespace Cloud_media_gallery.Services.Storage
{
    public record UploadResult(string StorageKey, string Url);

    public interface IMediaStorage
    {
        Task<UploadResult> UploadAsync(Stream stream, string storageKey, string contentType, CancellationToken ct);
        Task DeleteAsync(string storageKey, CancellationToken ct);
        string GetAccessUrl(string storageKey);
    }
}
