using System.ComponentModel.DataAnnotations;

namespace Cloud_media_gallery.Models
{
    public class Tag
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string OwnerUserId { get; set; } = default!;

        [Required, MaxLength(40)]
        public string Name { get; set; } = default!;

        public List<MediaFileTag> MediaFileTags { get; set; } = new();
    }
}
