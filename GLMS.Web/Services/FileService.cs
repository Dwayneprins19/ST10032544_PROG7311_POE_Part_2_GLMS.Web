namespace GLMS.Web.Services
{
    public class FileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileService> _logger;

        private static readonly string[] AllowedExtensions = { ".pdf" };
        private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB is the current cap

        public FileService(IWebHostEnvironment env, ILogger<FileService> logger)
        {
            _env = env;
            _logger = logger;
        }

        public async Task<(string relativePath, string fileName)> SaveContractFileAsync(IFormFile file)
        {
            ValidateFile(file);

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "contracts");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetFileName(file.FileName)}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            _logger.LogInformation("Saved contract file: {FileName}", uniqueFileName);

            return ($"/uploads/contracts/{uniqueFileName}", file.FileName);

        }

        public static void ValidateFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file has been uploaded, pleas do upload a document.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    $"File type '{extension}' is not allowed. Only PDF Files are accepted");

            if (file.Length > MaxFileSizeBytes)
                throw new InvalidOperationException(
                    $"File size has been exceeded. Maximum limit is 10MB. Try compressing the document and try again.");
        }

        public void DeleteFile(string relativePath)
        {
            try
            {
                var fullPath = Path.Combine(_env.WebRootPath, relativePath.TrimStart('/'));
                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    _logger.LogInformation("Deleted the old contract file: {Path}", relativePath);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "The file could not be deleted at {Path}", relativePath);
            }
        }
    }
}
