using Cloud_media_gallery.Data;
using Cloud_media_gallery.Models;
using Microsoft.EntityFrameworkCore;

namespace Cloud_media_gallery.Services
{
    public class TagService
    {
        private readonly AppDbContext _db;
        public TagService(AppDbContext db) => _db = db;

        public Task<List<Tag>> GetTagsAsync(string userId, CancellationToken ct)
            => _db.Tags.AsNoTracking()
                .Where(t => t.OwnerUserId == userId)
                .OrderBy(t => t.Name)
                .ToListAsync(ct);

        public async Task<Tag> CreateAsync(string userId, string name, CancellationToken ct)
        {
            name = (name ?? "").Trim();
            if (name.Length < 2 || name.Length > 40) throw new InvalidOperationException("Tag 2-40 characters");

            var exists = await _db.Tags.AnyAsync(t => t.OwnerUserId == userId && t.Name == name, ct);
            if (exists) throw new InvalidOperationException("This tag already exists");

            var tag = new Tag { OwnerUserId = userId, Name = name };
            _db.Tags.Add(tag);
            await _db.SaveChangesAsync(ct);
            return tag;
        }

        public async Task DeleteAsync(string userId, Guid tagId, CancellationToken ct)
        {
            var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Id == tagId && t.OwnerUserId == userId, ct);
            if (tag is null) return;

            _db.MediaFileTags.RemoveRange(_db.MediaFileTags.Where(x => x.TagId == tagId));
            _db.Tags.Remove(tag);
            await _db.SaveChangesAsync(ct);
        }

        public async Task AssignAsync(string userId, Guid mediaId, Guid tagId, CancellationToken ct)
        {
            var okMedia = await _db.MediaFiles.AnyAsync(m => m.Id == mediaId && m.OwnerUserId == userId, ct);
            var okTag = await _db.Tags.AnyAsync(t => t.Id == tagId && t.OwnerUserId == userId, ct);
            if (!okMedia || !okTag) throw new InvalidOperationException("No access");

            var exists = await _db.MediaFileTags.AnyAsync(x => x.MediaFileId == mediaId && x.TagId == tagId, ct);
            if (exists) return;

            _db.MediaFileTags.Add(new MediaFileTag { MediaFileId = mediaId, TagId = tagId });
            await _db.SaveChangesAsync(ct);
        }

        public async Task UnassignAsync(string userId, Guid mediaId, Guid tagId, CancellationToken ct)
        {
            var link = await _db.MediaFileTags.FirstOrDefaultAsync(x => x.MediaFileId == mediaId && x.TagId == tagId, ct);
            if (link is null) return;

            var okMedia = await _db.MediaFiles.AnyAsync(m => m.Id == mediaId && m.OwnerUserId == userId, ct);
            var okTag = await _db.Tags.AnyAsync(t => t.Id == tagId && t.OwnerUserId == userId, ct);
            if (!okMedia || !okTag) return;

            _db.MediaFileTags.Remove(link);
            await _db.SaveChangesAsync(ct);
        }
    }
}
