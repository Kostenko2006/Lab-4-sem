using AsyncDataLibrary.Attributes;
using AsyncDataLibrary.Infrastructure;
using AsyncDataLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AsyncDataLibrary.Repositories
{
    public class JsonRepository<T> : IRepository<T> where T : class
    {
        private readonly FileStorageProvider _storageProvider;
        private readonly IDataSerializer _serializer;
        private readonly string _fileName;

        public JsonRepository(FileStorageProvider storageProvider, IDataSerializer serializer)
        {
            _storageProvider = storageProvider;
            _serializer = serializer;

            // Отримуємо ім'я файлу з атрибута моделі T
            var attribute = typeof(T).GetCustomAttribute<FileNameAttribute>();
            _fileName = attribute != null ? attribute.FileName : $"{typeof(T).Name.ToLower()}s.json";
        }

        public IEnumerable<T> GetAll()
        {
            string json = _storageProvider.Read(_fileName);
            return _serializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public void SaveAll(IEnumerable<T> items)
        {
            string json = _serializer.Serialize(items);
            _storageProvider.Write(_fileName, json);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            string json = await _storageProvider.ReadAsync(_fileName);
            return _serializer.Deserialize<List<T>>(json) ?? new List<T>();
        }

        public async Task SaveAllAsync(IEnumerable<T> items)
        {
            string json = _serializer.Serialize(items);
            await _storageProvider.WriteAsync(_fileName, json);
        }
    }
}
