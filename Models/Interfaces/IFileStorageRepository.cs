using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace API_Model.Interfaces
{
    public interface IFileStorageRepository
    {
        Task<string> UploadFileAsync(IFormFile file, string cnic, string childFolder, string customFileName);
        Task<byte[]> DownloadFileAsync(string fileName, string cnic, string childFolder);
        Task<bool> DeleteFileAsync(string fileName, string cnic, string childFolder);
    }
}
