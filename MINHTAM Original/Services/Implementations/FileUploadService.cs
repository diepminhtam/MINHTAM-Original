using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Services.Implementations
{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<FileUploadService> _logger;

        public FileUploadService(IWebHostEnvironment environment, ILogger<FileUploadService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> UploadFileAsync(IFormFile file, string folder)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return null;

                // Validate file
                if (!ValidateFile(file))
                    return null;

                // Tạo folder nếu chưa tồn tại
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", folder);
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Tạo tên file unique
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var filePath = Path.Combine(uploadPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Return relative URL
                return $"/uploads/{folder}/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                return null;
            }
        }

        public async Task<List<string>> UploadFilesAsync(List<IFormFile> files, string folder)
        {
            var uploadedFiles = new List<string>();

            foreach (var file in files)
            {
                var fileUrl = await UploadFileAsync(file, folder);
                if (fileUrl != null)
                {
                    uploadedFiles.Add(fileUrl);
                }
            }

            return uploadedFiles;
        }

        public async Task<bool> DeleteFileAsync(string fileUrl)
        {
            try
            {
                if (string.IsNullOrEmpty(fileUrl))
                    return false;

                // Convert URL to physical path
                var filePath = Path.Combine(_environment.WebRootPath, fileUrl.TrimStart('/'));

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FileUrl}", fileUrl);
                return false;
            }
        }

        public async Task<bool> DeleteFilesAsync(List<string> fileUrls)
        {
            var allDeleted = true;

            foreach (var fileUrl in fileUrls)
            {
                if (!await DeleteFileAsync(fileUrl))
                {
                    allDeleted = false;
                }
            }

            return allDeleted;
        }

        public bool ValidateFile(IFormFile file, long maxFileSize = 5242880, string[]? allowedExtensions = null)
        {
            // Default allowed extensions for images
            allowedExtensions ??= new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

            // Check file size (default 5MB)
            if (file.Length > maxFileSize)
            {
                _logger.LogWarning("File size exceeds limit: {FileName}", file.FileName);
                return false;
            }

            // Check extension
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
            {
                _logger.LogWarning("File extension not allowed: {Extension}", extension);
                return false;
            }

            return true;
        }

        public async Task<string?> UploadAndResizeImageAsync(IFormFile file, string folder, int maxWidth = 1200, int maxHeight = 1200)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return null;

                // Validate file
                if (!ValidateFile(file))
                    return null;

                // Tạo folder nếu chưa tồn tại
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", folder);
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                // Tạo tên file unique
                var fileName = $"{Guid.NewGuid()}.jpg";
                var filePath = Path.Combine(uploadPath, fileName);

                // Load, resize và save image
                using (var image = await Image.LoadAsync(file.OpenReadStream()))
                {
                    // Resize nếu cần
                    if (image.Width > maxWidth || image.Height > maxHeight)
                    {
                        image.Mutate(x => x.Resize(new ResizeOptions
                        {
                            Size = new Size(maxWidth, maxHeight),
                            Mode = ResizeMode.Max
                        }));
                    }

                    // Save as JPEG with quality 85
                    await image.SaveAsJpegAsync(filePath, new SixLabors.ImageSharp.Formats.Jpeg.JpegEncoder
                    {
                        Quality = 85
                    });
                }

                // Return relative URL
                return $"/uploads/{folder}/{fileName}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading and resizing image");
                return null;
            }
        }

        public async Task<string?> UploadImageAsync(IFormFile file, string folder)
        {
            // Alias for UploadFileAsync
            return await UploadFileAsync(file, folder);
        }
    }
}
