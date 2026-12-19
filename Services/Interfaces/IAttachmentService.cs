namespace GYMSystem_Part07.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UplodaAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default);

        bool Delete(string fileName, string folderName, CancellationToken ct = default);

        (Stream stream, string contentType)? GetFile(string fileName, string folderName);

    }
}
