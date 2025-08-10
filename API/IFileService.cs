namespace StartMyNewApp.Services
{
    public interface IFileService
    {
        Task<string> SaveAsync(IFormFile file, string subfolder = "uploads");
        Task<bool> DeleteAsync(string relativePath);
    }
}
