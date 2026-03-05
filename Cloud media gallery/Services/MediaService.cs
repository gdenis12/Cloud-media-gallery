using Cloud_media_gallery.Data;
using Cloud_media_gallery.Models;
using Cloud_media_gallery.Services.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Cloud_media_gallery.Services
{
    public class MediaService
    {
        private readonly AppDbContext _db;
        private readonly MediaStorageFactory _factory;
        private readonly StorageOptions _opt;

        public MediaService(AppDbContext db, MediaStorageFactory factory, IOptions<StorageOptions> opt)
        {
            _db = db;
            _factory = factory;
            _opt = opt.Value;
        }

        public async Task<MediaFile> UploadAsync(string userId, IFormFile file, CancellationToken ct)
        {
            if (file is null || file.Length == 0) throw new InvalidOperationException("The file is empty");
            if (file.Length > _opt.Limits.MaxBytes) throw new InvalidOperationException("The file is large (max 50MB)");

            if (!FileValidation.TryGetMediaType(file.ContentType, out var mediaType))
                throw new InvalidOperationException("Invalid file type");

            var ext = FileValidation.SafeExtension(file.FileName, file.ContentType);
            var storageKey = $"{userId}/{Guid.NewGuid():N}{ext}";

            var storage = _factory.Create();
            await using var stream = file.OpenReadStream();

            var upload = await storage.UploadAsync(stream, storageKey, file.ContentType, ct);

            var entity = new MediaFile
            {
                OwnerUserId = userId,
                OriginalFileName = Path.GetFileName(file.FileName),
                ContentType = file.ContentType,
                MediaType = mediaType,
                SizeBytes = file.Length,
                UploadedAtUtc = DateTime.UtcNow,
                StorageKey = upload.StorageKey,
                Url = upload.Url
            };

            _db.MediaFiles.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<List<MediaFile>> GetGalleryAsync(string userId, MediaType? type, Guid? tagId, string? q, CancellationToken ct)
        {
            var query = _db.MediaFiles
                .Include(m => m.MediaFileTags)
                .AsNoTracking()
                .Where(m => m.OwnerUserId == userId);

            if (type.HasValue) query = query.Where(m => m.MediaType == type.Value);
            if (!string.IsNullOrWhiteSpace(q))
            {
                var s = q.Trim().ToLower();
                query = query.Where(m => m.OriginalFileName.ToLower().Contains(s));
            }
            if (tagId.HasValue) query = query.Where(m => m.MediaFileTags.Any(x => x.TagId == tagId.Value));

            return await query.OrderByDescending(m => m.UploadedAtUtc).ToListAsync(ct);
        }

        public void RefreshUrls(IEnumerable<MediaFile> files)
        {
            var storage = _factory.Create();
            foreach (var f in files) f.Url = storage.GetAccessUrl(f.StorageKey);
        }

        public async Task DeleteAsync(string userId, Guid id, CancellationToken ct)
        {
            var file = await _db.MediaFiles
                .Include(x => x.MediaFileTags)
                .FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId, ct);

            if (file is null) throw new InvalidOperationException("File not found or not accessible");

            var storage = _factory.Create();
            await storage.DeleteAsync(file.StorageKey, ct);

            _db.MediaFileTags.RemoveRange(file.MediaFileTags);
            _db.MediaFiles.Remove(file);
            await _db.SaveChangesAsync(ct);
        }
    }
}
