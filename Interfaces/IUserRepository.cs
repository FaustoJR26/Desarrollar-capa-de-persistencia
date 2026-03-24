
using BookEat.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookEat.Persistence.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAll();
        Task<User> GetById(int id);
        Task Add(User entity);
        Task Update(User entity);
        Task Delete(User entity);
    }
}
