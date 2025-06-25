using Lurnyx.Resources.Messages;
using Lurnyx.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Lurnyx.Infrastructure.Services
{
    public class SupabaseStorageService : IFileStorageService
    {
        private readonly string _supabaseUrl;
        private readonly string _supabaseKey;
        private readonly string _imageBucketName;
        private readonly string _fileBucketName;

        // Image validation constants
        private const int MaxImageSize = 2 * 1024 * 1024; // 2MB
        private static readonly string[] AllowedImageExtensions = { ".png", ".jpg", ".jpeg", ".webp" };
        private static readonly string[] AllowedImageMimeTypes = { "image/png", "image/jpeg", "image/webp" };

        // File validation constants
        private const int MaxFileSize = 10 * 1024 * 1024; // 10MB
        private static readonly string[] AllowedFileExtensions = { ".png", ".jpg", ".jpeg", ".webp", ".pdf", ".pptx", ".mp4" };
        private static readonly string[] AllowedFileMimeTypes = { "image/png", "image/jpeg", "image/webp", "application/pdf", "application/vnd.openxmlformats-officedocument.presentationml.presentation", "video/mp4" };

        public SupabaseStorageService(IConfiguration configuration)
        {
            _supabaseUrl = configuration["Supabase:Url"] ?? throw new ArgumentNullException(nameof(configuration), "Supabase URL cannot be null.");
            _supabaseKey = configuration["Supabase:ApiKey"] ?? throw new ArgumentNullException(nameof(configuration), "Supabase API Key cannot be null.");
            _imageBucketName = configuration["Supabase:ImageBucketName"] ?? throw new ArgumentNullException(nameof(configuration), "Supabase ImageBucketName cannot be null.");
            _fileBucketName = configuration["Supabase:FileBucketName"] ?? throw new ArgumentNullException(nameof(configuration), "Supabase FileBucketName cannot be null.");
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folder)
        {
            ValidateFile(file, MaxImageSize, AllowedImageExtensions, AllowedImageMimeTypes, Errors.InvalidImage);
            // Use the dedicated image bucket
            return await UploadAsync(file, _imageBucketName, folder);
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            ValidateFile(file, MaxFileSize, AllowedFileExtensions, AllowedFileMimeTypes, Errors.InvalidFile);
            // Use the dedicated file bucket
            return await UploadAsync(file, _fileBucketName, folder);
        }

        public async Task<List<string>> UploadFilesAsync(List<IFormFile> files, string folder)
        {
            var urls = new List<string>();
            foreach (var file in files)
            {
                // Each file goes into the general file bucket
                urls.Add(await UploadFileAsync(file, folder));
            }
            return urls;
        }

        private void ValidateFile(IFormFile file, long maxSize, string[] allowedExtensions, string[] allowedMimeTypes, string errorMessage)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException(Errors.FileCannotBeEmpty);
            }

            if (file.Length > maxSize)
            {
                var maxSizeInMB = maxSize / (1024 * 1024);
                throw new ArgumentException(string.Format(Errors.FileExceedsSizeLimit, maxSizeInMB));
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException($"{errorMessage} {Errors.InvalidFileExtension}");
            }

            if (!allowedMimeTypes.Contains(file.ContentType.ToLowerInvariant()))
            {
                throw new ArgumentException($"{errorMessage} {Errors.InvalidMimeType}");
            }
        }

        private async Task<string> UploadAsync(IFormFile file, string bucketName, string folder)
        {
            var client = new Supabase.Client(_supabaseUrl, _supabaseKey);
            await client.InitializeAsync();

            var storage = client.Storage;
            var bucket = storage.From(bucketName);

            // Path Generation Logic
            var now = DateTime.UtcNow;
            var yearMonth = now.ToString("yyyy-MM"); // e.g., "2025-06"
            var day = now.ToString("dd");             // e.g., "25"
            var randomFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            // Combine to create the full path, e.g., "training-category-images/2025-06/25/your-guid.jpg"
            // We use Path.Combine for safety and then replace backslashes to ensure URL-friendly forward slashes.
            var supabasePath = Path.Combine(folder, yearMonth, day, randomFileName).Replace('\\', '/');
            // End Path Generation Logic

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                memoryStream.Position = 0;

                // Upload to the full generated path
                var response = await bucket.Upload(memoryStream.ToArray(), supabasePath, new Supabase.Storage.FileOptions { CacheControl = "3600", Upsert = false, ContentType = file.ContentType });

                if (response == null || !response.Contains(supabasePath))
                {
                    throw new Exception(Errors.FileUploadFailed);
                }
            }
            
            // Get the public URL for the full generated path
            var publicUrl = bucket.GetPublicUrl(supabasePath);

            if (string.IsNullOrEmpty(publicUrl))
            {
                throw new Exception(Errors.FailedToGetPublicUrl);
            }

            return publicUrl;
        }
    }
}
