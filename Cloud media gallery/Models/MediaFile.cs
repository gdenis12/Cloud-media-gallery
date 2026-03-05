using System.ComponentModel.DataAnnotations;

namespace Cloud_media_gallery.Models
{
    public class MediaFile
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string OwnerUserId { get; set; } = default!;

        [Required, MaxLength(260)]
        public string OriginalFileName { get; set; } = default!;

        [Required, MaxLength(120)]
        public string ContentType { get; set; } = default!;

        public MediaType MediaType { get; set; }

        public long SizeBytes { get; set; }
        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;


        [Required, MaxLength(512)]
        public string StorageKey { get; set; } = default!;


        [Required, MaxLength(2000)]
        public string Url { get; set; } = default!;

        public List<MediaFileTag> MediaFileTags { get; set; } = new();
    }
}
