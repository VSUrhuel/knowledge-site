using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lurnyx.Services.Interfaces.Users
{
    public interface IUserResourceDownloadService
    {
        // TO BE IMPROVED
        Task<bool> IsDownloaded(int resourceMaterialId);
        Task AddUserResourceDownload(int resourceMaterialId);
        Task UpdateUserResourceDownload(int resourceMaterialId);
    }
}
