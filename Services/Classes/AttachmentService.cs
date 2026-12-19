using GYMSystem_Part07.Services.Interfaces;

namespace GYMSystem_Part07.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxSizeLength = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtnesion = { ".png", ".jpg", ".jpeg" };

        private readonly IWebHostEnvironment environment;

        public AttachmentService(IWebHostEnvironment environment)
        {
            this.environment = environment;
        }

        private string GetFolderPath(string FolderName)
        {
            return Path.Combine(environment.ContentRootPath, FolderName);
        }

        public async Task<string?> UplodaAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead)
                return null!;

            if (fileStream.Length == 0)
                return null!;
            
            if (fileStream.Length > MaxSizeLength)
                return null!;

            var Extnesion = Path.GetExtension(fileName);

            if (string.IsNullOrEmpty(Extnesion) || !AllowedExtnesion.Contains(Extnesion))
                return null!;

            var upoladFolderPath = GetFolderPath(folderName);

            Directory.CreateDirectory(upoladFolderPath);

            var storedFileName = $"{Guid.NewGuid()}{Extnesion}";

            var fileFullPath = Path.Combine(upoladFolderPath, storedFileName);

            try
            {

                using var fs = new FileStream(fileFullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);

                return storedFileName;

            }catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null!;
            }

        }

        public bool Delete(string fileName, string folderName, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                if (!File.Exists(fullPath))
                    return false;

                File.Delete(fullPath);

                return false;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
                return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath))
                return null;

            var ContentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet"
            };

            var Stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

            return (Stream, ContentType);
        }
    }
}
