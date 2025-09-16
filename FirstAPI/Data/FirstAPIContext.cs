using FirstAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstAPI.Data
{
    public class FirstAPIContext : DbContext
    {

        public FirstAPIContext (DbContextOptions<FirstAPIContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Book>().HasData(
                 new Book
                 {
                     Id = 1,
                     Title = "Solo Leveling",
                     Author = "Chugong",
                     YearPublished = 2016
                 },
            new Book
            {
                Id = 2,
                Title = "Kimetsu No Yaiba",
                Author = "Asian",
                YearPublished = 2019
            },
            new Book
            {
                Id = 3,
                Title = "One Piece",
                Author = "Oda",
                YearPublished = 1997
            },
            new Book
            {
                Id = 4,
                Title = "Naruto",
                Author = "Kishimoto",
                YearPublished = 1999

            },
            new Book
            {
                Id = 5,
                Title = "Attack On Titan",
                Author = "Isayama",
                YearPublished = 2009
            },
            new Book
            {
                Id = 6,
                Title = "Bleach",
                Author = "Kubo",
                YearPublished = 2001
            }


                );
        }
        public DbSet<Book> Books { get; set; }
    }
}
