
using BookEat.Persistence.Base;
using BookEat.Persistence.Interfaces;
using BookEat.Persistence.Context;
using BookEat.Domain.Entities;

namespace BookEat.Persistence.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(BookEatContext context) : base(context) {}
    }
}
