using AsyncDataLibrary.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AsyncDataLibrary.Infrastructure
{
    public class JsonDataSerializer : IDataSerializer
    {
        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public string Serialize<T>(T obj) => JsonSerializer.Serialize(obj, _options);

        public T Deserialize<T>(string json) => JsonSerializer.Deserialize<T>(json, _options);

        public async Task SerializeAsync<T>(Stream stream, T obj)
        {
            await JsonSerializer.SerializeAsync(stream, obj, _options);
        }

        public async Task<T> DeserializeAsync<T>(Stream stream)
        {
            return await JsonSerializer.DeserializeAsync<T>(stream, _options);
        }
    }
}
