
using Microsoft.EntityFrameworkCore;
using BookEat.Domain.Entities;

namespace BookEat.Persistence.Context
{
    public class BookEatContext : DbContext
    {
        public BookEatContext(DbContextOptions<BookEatContext> options) : base(options) {}

        public DbSet<User> Users { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
    }
}
