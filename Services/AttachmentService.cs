namespace GymManagement.Services
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment environment, ILogger<AttachmentService> logger)
        {
            _environment = environment;
            _logger = logger;
        }

        public async Task<string?> UploadAsync(Stream stream, string fileName, string folderName, CancellationToken cancellationToken = default)
        {
            if (stream == null || !stream.CanRead || stream.Length == 0)
                return null;

            if (stream.Length > MaxFileSize)
            {
                _logger.LogWarning("Upload rejected: file is larger than 5 MB.");
                return null;
            }

            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(extension))
            {
                _logger.LogWarning("Upload rejected: extension {Extension} is not allowed.", extension);
                return null;
            }

            try
            {
                var folderPath = GetFolderPath(folderName);
                Directory.CreateDirectory(folderPath);

                var newFileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(folderPath, newFileName);

                using var fileStream = new FileStream(filePath, FileMode.Create);
                await stream.CopyToAsync(fileStream, cancellationToken);

                return newFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Upload failed.");
                return null;
            }
        }

        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return false;

            try
            {
                var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(filePath))
                    return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete failed for {FileName}.", fileName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrWhiteSpace(fileName) || string.IsNullOrWhiteSpace(folderName))
                return null;

            var filePath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));
            if (!File.Exists(filePath))
                return null;

            var contentType = Path.GetExtension(filePath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contentType);
        }

        // one place builds the path, so upload, delete and get always agree
        private string GetFolderPath(string folderName)
        {
            return Path.Combine(_environment.ContentRootPath, folderName);
        }
    }
}
