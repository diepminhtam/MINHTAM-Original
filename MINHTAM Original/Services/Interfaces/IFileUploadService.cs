namespace MINHTAM_Original.Services.Interfaces
{
    /// <summary>
    /// Interface cho File Upload Service - Upload hình ảnh
    /// </summary>
    public interface IFileUploadService
    {
        /// <summary>
        /// Upload một file
        /// </summary>
        Task<string?> UploadFileAsync(IFormFile file, string folder);

        /// <summary>
        /// Upload nhiều files
        /// </summary>
        Task<List<string>> UploadFilesAsync(List<IFormFile> files, string folder);

        /// <summary>
        /// Xóa file
        /// </summary>
        Task<bool> DeleteFileAsync(string fileUrl);

        /// <summary>
        /// Xóa nhiều files
        /// </summary>
        Task<bool> DeleteFilesAsync(List<string> fileUrls);

        /// <summary>
        /// Validate file upload
        /// </summary>
        bool ValidateFile(IFormFile file, long maxFileSize = 5242880, string[]? allowedExtensions = null);

        /// <summary>
        /// Resize và optimize hình ảnh
        /// </summary>
        Task<string?> UploadAndResizeImageAsync(IFormFile file, string folder, int maxWidth = 1200, int maxHeight = 1200);

        /// <summary>
        /// Upload hình ảnh (alias cho UploadFileAsync)
        /// </summary>
        Task<string?> UploadImageAsync(IFormFile file, string folder);
    }
}
