using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncDataLibrary.Interfaces
{
    public interface IRepository<T> where T : class
    {
        // Синхронні операції
        IEnumerable<T> GetAll();
        void SaveAll(IEnumerable<T> items);

        // Асинхронні операції
        Task<IEnumerable<T>> GetAllAsync();
        Task SaveAllAsync(IEnumerable<T> items);
    }
}
