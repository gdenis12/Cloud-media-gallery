namespace Cloud_media_gallery.Models
{
    public class MediaFileTag
    {
        public Guid MediaFileId { get; set; }
        public MediaFile MediaFile { get; set; } = default!;

        public Guid TagId { get; set; }
        public Tag Tag { get; set; } = default!;
    }
}
