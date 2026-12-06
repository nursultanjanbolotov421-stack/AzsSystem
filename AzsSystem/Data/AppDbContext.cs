using AzsSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AzsSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<ClientCategory> ClientCategories => Set<ClientCategory>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<FuelProduct> FuelProducts => Set<FuelProduct>();
        public DbSet<FuelTransaction> FuelTransactions => Set<FuelTransaction>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Equipment> Equipment => Set<Equipment>();
        public DbSet<AppUser> AppUsers => Set<AppUser>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // Нельзя удалить категорию, пока в ней есть клиенты
            b.Entity<Client>()
                .HasOne(c => c.Category).WithMany(c => c.Clients)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Нельзя удалить ГСМ, по которому есть операции
            b.Entity<FuelTransaction>()
                .HasOne(t => t.FuelProduct).WithMany(p => p.Transactions)
                .HasForeignKey(t => t.FuelProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // При удалении клиента операции остаются, но без клиента
            b.Entity<FuelTransaction>()
                .HasOne(t => t.Client).WithMany(c => c.Transactions)
                .HasForeignKey(t => t.ClientId)
                .OnDelete(DeleteBehavior.SetNull);

            // Инвентарный номер не должен повторяться
            b.Entity<Equipment>().HasIndex(e => e.InventoryNumber).IsUnique();

            // Логин пользователя не должен повторяться
            b.Entity<AppUser>().HasIndex(u => u.UserName).IsUnique();

            // Точность чисел: 18 цифр, 2 после запятой
            b.Entity<FuelProduct>().Property(p => p.PricePerUnit).HasPrecision(18, 2);
            b.Entity<FuelProduct>().Property(p => p.Quantity).HasPrecision(18, 2);
            b.Entity<FuelProduct>().Property(p => p.MinQuantity).HasPrecision(18, 2);
            b.Entity<FuelTransaction>().Property(t => t.Quantity).HasPrecision(18, 2);
            b.Entity<FuelTransaction>().Property(t => t.PricePerUnit).HasPrecision(18, 2);

            // Начальные данные
            b.Entity<ClientCategory>().HasData(
                new ClientCategory { Id = 1, Name = "Частный клиент", Description = "Физические лица" },
                new ClientCategory { Id = 2, Name = "Корпоративный клиент", Description = "Организации и предприятия" },
                new ClientCategory { Id = 3, Name = "Постоянный клиент", Description = "Клиенты с дисконтной картой" });

            b.Entity<FuelProduct>().HasData(
                new FuelProduct { Id = 1, Name = "АИ-92", Unit = "л", PricePerUnit = 58.50m, Quantity = 12000, MinQuantity = 2000 },
                new FuelProduct { Id = 2, Name = "АИ-95", Unit = "л", PricePerUnit = 62.00m, Quantity = 9000, MinQuantity = 2000 },
                new FuelProduct { Id = 3, Name = "Дизельное топливо", Unit = "л", PricePerUnit = 64.00m, Quantity = 15000, MinQuantity = 3000 },
                new FuelProduct { Id = 4, Name = "Газ (пропан)", Unit = "л", PricePerUnit = 32.00m, Quantity = 5000, MinQuantity = 1000 });
        }
    }
}