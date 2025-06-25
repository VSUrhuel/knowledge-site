using Microsoft.AspNetCore.Http;

namespace Lurnyx.Services.Interfaces
{
    /// <summary>
    /// Provides an interface for file storage operations.
    /// </summary>
    public interface IFileStorageService
    {
        /// <summary>
        /// Uploads an image to the specified storage bucket.
        /// </summary>
        /// <param name="file">The image file to upload.</param>
        /// <param name="bucketName">The name of the storage bucket.</param>
        /// <returns>The public URL of the uploaded image.</returns>
        Task<string> UploadImageAsync(IFormFile file, string bucketName);

        /// <summary>
        /// Uploads a single file to the specified storage bucket.
        /// </summary>
        /// <param name="file">The file to upload.</param>
        /// <param name="bucketName">The name of the storage bucket.</param>
        /// <returns>The public URL of the uploaded file.</returns>
        Task<string> UploadFileAsync(IFormFile file, string bucketName);

        /// <summary>
        /// Uploads multiple files to the specified storage bucket.
        /// </summary>
        /// <param name="files">The list of files to upload.</param>
        /// <param name="bucketName">The name of the storage bucket.</param>
        /// <returns>A list of public URLs for the uploaded files.</returns>
        Task<List<string>> UploadFilesAsync(List<IFormFile> files, string bucketName);
    }
}
