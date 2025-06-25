using Lurnyx.Infrastructure.Helpers;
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
        }

        public async Task<string> UploadImageAsync(IFormFile file, string bucketName)
        {
            ValidateFile(file, MaxImageSize, AllowedImageExtensions, AllowedImageMimeTypes, Errors.InvalidImage);

            return await UploadAsync(file, bucketName);
        }

        public async Task<string> UploadFileAsync(IFormFile file, string bucketName)
        {
            ValidateFile(file, MaxFileSize, AllowedFileExtensions, AllowedFileMimeTypes, Errors.InvalidFile);

            var sanitizedFileName = FileHelpers.SanitizeFileName(file.FileName);
            // Even though we use a sanitized name conceptually, the stored name is random.
            // We pass the original file to UploadAsync to preserve metadata if needed.
            return await UploadAsync(file, bucketName);
        }

        public async Task<List<string>> UploadFilesAsync(List<IFormFile> files, string bucketName)
        {
            var urls = new List<string>();
            foreach (var file in files)
            {
                urls.Add(await UploadFileAsync(file, bucketName));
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

        private async Task<string> UploadAsync(IFormFile file, string bucketName)
        {
            var client = new Supabase.Client(_supabaseUrl, _supabaseKey);
            await client.InitializeAsync();

            var storage = client.Storage;
            var bucket = storage.From(bucketName);

            var randomFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            using (var memoryStream = new MemoryStream())
            {
                await file.CopyToAsync(memoryStream);
                memoryStream.Position = 0;
                
                var response = await bucket.Upload(memoryStream.ToArray(), randomFileName, new Supabase.Storage.FileOptions { CacheControl = "3600", Upsert = false, ContentType = file.ContentType });
                
                if (response == null || !response.Contains(randomFileName))
                {
                    throw new Exception(Errors.FileUploadFailed);
                }
            }

            var publicUrl = bucket.GetPublicUrl(randomFileName);

            if (string.IsNullOrEmpty(publicUrl))
            {
                 throw new Exception(Errors.FailedToGetPublicUrl);
            }
            
            return publicUrl;
        }
    }
}
