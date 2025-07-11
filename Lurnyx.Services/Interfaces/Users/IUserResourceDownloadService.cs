namespace Lurnyx.Services.Interfaces.Users
{
    public interface IUserResourceDownloadService
    {
        Task AddUserResourceDownload(int resourceMaterialId);
        Task<bool> IsDownloaded(int resourceMaterialId);
        Task UpdateUserResourceDownload(int resourceMaterialId);
    }
}
