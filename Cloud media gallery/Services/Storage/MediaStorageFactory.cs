using Microsoft.Extensions.Options;

namespace Cloud_media_gallery.Services.Storage
{
    public class MediaStorageFactory
    {
        private readonly StorageOptions _opt;
        private readonly IServiceProvider _sp;

        public MediaStorageFactory(IOptions<StorageOptions> opt, IServiceProvider sp)
        {
            _opt = opt.Value;
            _sp = sp;
        }

        public IMediaStorage Create()
            => string.Equals(_opt.Mode, "Azure", StringComparison.OrdinalIgnoreCase)
                ? _sp.GetRequiredService<AzureBlobMediaStorage>()
                : _sp.GetRequiredService<LocalMediaStorage>();
    }
}
