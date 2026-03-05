using Cloud_media_gallery.Models;

namespace Cloud_media_gallery.Services
{
    public class FileValidation
    {
        private static readonly HashSet<string> ImageTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/jpeg","image/png","image/webp","image/gif"
    };

        private static readonly HashSet<string> VideoTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        "video/mp4","video/webm","video/quicktime"
    };

        public static bool TryGetMediaType(string contentType, out MediaType mediaType)
        {
            if (ImageTypes.Contains(contentType)) { mediaType = MediaType.Image; return true; }
            if (VideoTypes.Contains(contentType)) { mediaType = MediaType.Video; return true; }
            mediaType = default;
            return false;
        }

        public static string SafeExtension(string fileName, string contentType)
        {
            var ext = Path.GetExtension(fileName);
            if (!string.IsNullOrWhiteSpace(ext) && ext.Length <= 10) return ext.ToLowerInvariant();

            return contentType switch
            {
                "image/jpeg" => ".jpg",
                "image/png" => ".png",
                "image/webp" => ".webp",
                "image/gif" => ".gif",
                "video/mp4" => ".mp4",
                "video/webm" => ".webm",
                "video/quicktime" => ".mov",
                _ => ""
            };
        }
    }
}
