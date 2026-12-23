namespace GymManagement.Services
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream stream, string fileName, string folderName, CancellationToken cancellationToken = default);
        bool Delete(string fileName, string folderName);
        (Stream Stream, string ContentType)? GetFile(string fileName, string folderName);
    }
}
