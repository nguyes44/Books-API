using FirstAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Data
{
    public class FirstAPIContext : DbContext
    {
        public FirstAPIContext(DbContextOptions<FirstAPIContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "hello",
                    Author = "me",
                    YearPublished = 1990

                },
                new Book
                {
                    Id = 2,
                    Title = "world",
                    Author = "me",
                    YearPublished = 1990

                },
                new Book
                {
                    Id = 3,
                    Title = "!",
                    Author = "me",
                    YearPublished = 1990

                }
                );
        }

        public DbSet<Book> Books { get; set; }
    }
}
