namespace Cloud_media_gallery.Services.Storage
{
    public class StorageOptions
    {
        public string Mode { get; set; } = "Local"; 

        public AzureOptions Azure { get; set; } = new();
        public LocalOptions Local { get; set; } = new();
        public LimitsOptions Limits { get; set; } = new();

        public class AzureOptions
        {
            public string ConnectionString { get; set; } = "";
            public string Container { get; set; } = "media";
        }

        public class LocalOptions
        {
            public string RootPath { get; set; } = "wwwroot/uploads";
        }

        public class LimitsOptions
        {
            public long MaxBytes { get; set; } = 50 * 1024 * 1024;
        }
    }
}
