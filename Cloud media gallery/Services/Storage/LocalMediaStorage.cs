using Microsoft.Extensions.Options;

namespace Cloud_media_gallery.Services.Storage
{
    public class LocalMediaStorage : IMediaStorage
    {
        private readonly StorageOptions _opt;
        private readonly IWebHostEnvironment _env;

        public LocalMediaStorage(IOptions<StorageOptions> opt, IWebHostEnvironment env)
        {
            _opt = opt.Value;
            _env = env;
        }

        public async Task<UploadResult> UploadAsync(Stream stream, string storageKey, string contentType, CancellationToken ct)
        {
            var root = Path.Combine(_env.ContentRootPath, _opt.Local.RootPath);
            var fullPath = Path.Combine(root, storageKey.Replace('/', Path.DirectorySeparatorChar));

            Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

            await using var fs = File.Create(fullPath);
            await stream.CopyToAsync(fs, ct);

            var url = "/uploads/" + storageKey.Replace('\\', '/');
            return new UploadResult(storageKey, url);
        }

        public Task DeleteAsync(string storageKey, CancellationToken ct)
        {
            var root = Path.Combine(_env.ContentRootPath, _opt.Local.RootPath);
            var fullPath = Path.Combine(root, storageKey.Replace('/', Path.DirectorySeparatorChar));

            if (File.Exists(fullPath)) File.Delete(fullPath);
            return Task.CompletedTask;
        }

        public string GetAccessUrl(string storageKey)
            => "/uploads/" + storageKey.Replace('\\', '/');
    }
}
