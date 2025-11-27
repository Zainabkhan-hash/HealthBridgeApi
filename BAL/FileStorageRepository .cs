using System;
using System.Collections.Generic;
using System.Text;
using API_Model.Interfaces;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace API_DAL.Repository
{
  

    public class FileStorageRepository : IFileStorageRepository
    {
        private readonly string _storagePath;

        public FileStorageRepository()
        {
            _storagePath = Path.Combine(Directory.GetCurrentDirectory(), "UploadedFiles");

            // Ensure the directory exists
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        // Upload file and return the path
        public async Task<string> UploadFileAsync(IFormFile file, string cnic, string childFolder, string customFileName)
        {
            if (file == null || file.Length == 0)
            {
                throw new FileNotFoundException("No file uploaded.");
            }

            // Create a folder for the CNIC (using CNIC as folder name)
            var cnicFolderPath = Path.Combine(_storagePath, cnic,childFolder);

            // Ensure the CNIC folder exists
            if (!Directory.Exists(cnicFolderPath))
            {
                Directory.CreateDirectory(cnicFolderPath);
            }
            // Generate a unique file name for the uploaded file (using the original file name)
            var fileExtension = Path.GetExtension(file.FileName); // Get the file extension (e.g., .jpg, .pdf)
            var uniqueFileName = Path.GetFileName(customFileName); // You can modify this to create unique file names if needed


            var filePath = Path.Combine(cnicFolderPath, uniqueFileName);
            if (!File.Exists(filePath))
            {

                // Save the file to the server
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(fileStream);
                }
            }

            return filePath;
        }

        // Download file and return its content as a byte array
        public async Task<byte[]> DownloadFileAsync(string fileName, string cnic, string childFolder)
        {
            //var filePath = Path.Combine(_storagePath, fileName);

            //if (!File.Exists(filePath))
            //{
            //    throw new FileNotFoundException("File not found.");
            //}

            //return await File.ReadAllBytesAsync(filePath);
            var filePath = Path.Combine(_storagePath, cnic,childFolder, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.");
            }

            return await File.ReadAllBytesAsync(filePath);
        }

       

        // Delete the file and return whether the operation succeeded
        public async Task<bool> DeleteFileAsync(string fileName, string cnic,string childFolder)
        {
            //var filePath = Path.Combine(_storagePath, fileName);

            //if (!File.Exists(filePath))
            //{
            //    throw new FileNotFoundException("File not found.");
            //}

            //File.Delete(filePath);
            //return true;
            if (fileName != null)
            {
                var filePath = Path.Combine(_storagePath, cnic, childFolder, fileName ?? "");

                if (File.Exists(filePath))
                {


                    File.Delete(filePath);
                    return true;
                }
                return true;
            }
            else
                return true;
        }
    }

}
