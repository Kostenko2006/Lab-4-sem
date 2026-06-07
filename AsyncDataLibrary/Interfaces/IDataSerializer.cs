using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncDataLibrary.Interfaces
{
    public interface IDataSerializer
    {
        string Serialize<T>(T obj);
        T Deserialize<T>(string json);

        // Для асинхронної роботи безпосередньо зі стрімами (опціонально, але корисно)
        Task SerializeAsync<T>(Stream stream, T obj);
        Task<T> DeserializeAsync<T>(Stream stream);
    }
}
