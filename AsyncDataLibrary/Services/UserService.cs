using AsyncDataLibrary.Interfaces;
using AsyncDataLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsyncDataLibrary.Services
{
    public class UserService
    {
        private readonly IRepository<User> _repository;

        public UserService(IRepository<User> repository)
        {
            _repository = repository;
        }

        // --- СИНХРОННІ МЕТОДИ ---
        public IEnumerable<User> GetAllUsers() => _repository.GetAll();

        public void AddUser(User user)
        {
            var users = _repository.GetAll().ToList();
            users.Add(user);
            _repository.SaveAll(users);
        }

        // --- АСИНХРОННІ МЕТОДИ ---
        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task AddUserAsync(User user)
        {
            // Читаємо асинхронно
            var users = (await _repository.GetAllAsync()).ToList();
            users.Add(user);
            // Записуємо асинхронно
            await _repository.SaveAllAsync(users);
        }

        public async Task<User> GetByIdAsync(Guid id)
        {
            var users = await _repository.GetAllAsync();
            return users.FirstOrDefault(u => u.Id == id);
        }
    }
}
