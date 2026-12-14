using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Shmonin.Models; // <-- Пространство имен нашего проекта

namespace Shmonin.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Добавляем таблицу товаров
        public DbSet<Product> Products { get; set; }
    }
}