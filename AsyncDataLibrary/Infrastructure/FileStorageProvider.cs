using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncDataLibrary.Infrastructure
{
    public class FileStorageProvider
    {
        private readonly string _basePath;

        public FileStorageProvider(string basePath = "Data")
        {
            _basePath = basePath;
            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        public string GetFilePath(string fileName) => Path.Combine(_basePath, fileName);

        public string Read(string fileName)
        {
            string path = GetFilePath(fileName);
            return File.Exists(path) ? File.ReadAllText(path) : "[]";
        }

        public void Write(string fileName, string content)
        {
            File.WriteAllText(GetFilePath(fileName), content);
        }

        public async Task<string> ReadAsync(string fileName)
        {
            string path = GetFilePath(fileName);
            if (!File.Exists(path)) return "[]";
            return await File.ReadAllTextAsync(path);
        }

        public async Task WriteAsync(string fileName, string content)
        {
            await File.WriteAllTextAsync(GetFilePath(fileName), content);
        }
    }
}
