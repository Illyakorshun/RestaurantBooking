using Microsoft.EntityFrameworkCore;
using RestaurantBooking.Models;
using System;

namespace RestaurantBooking.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        
        // Таблиці бази даних
        public DbSet<Table> Tables { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // ===================== СТОЛИ =====================
            modelBuilder.Entity<Table>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Name).IsRequired().HasMaxLength(100);
                entity.Property(t => t.Capacity).IsRequired();
                entity.Property(t => t.Location).HasMaxLength(50);
                entity.Property(t => t.Description).HasMaxLength(500);
                entity.HasIndex(t => t.IsActive);
            });
            
            modelBuilder.Entity<Table>().HasData(
                new Table { Id = 1, Name = "Столик біля вікна 1", Capacity = 2, Location = "window", IsActive = true, Description = "Романтичне місце з видом на місто" },
                new Table { Id = 2, Name = "Столик біля вікна 2", Capacity = 2, Location = "window", IsActive = true, Description = "Затишний куточок для двох" },
                new Table { Id = 3, Name = "VIP столик", Capacity = 4, Location = "vip", IsActive = true, Description = "Окрема зона з диваном" },
                new Table { Id = 4, Name = "Сімейний столик", Capacity = 6, Location = "family", IsActive = true, Description = "Великий стіл для всієї родини" },
                new Table { Id = 5, Name = "Тераса 1", Capacity = 4, Location = "terrace", IsActive = true, Description = "На свіжому повітрі" },
                new Table { Id = 6, Name = "Барна стійка", Capacity = 2, Location = "bar", IsActive = true, Description = "Біля бару, чудово для коктейлів" },
                new Table { Id = 7, Name = "Тераса 2", Capacity = 4, Location = "terrace", IsActive = true, Description = "Тераса з видом на фонтан" },
                new Table { Id = 8, Name = "VIP ложа", Capacity = 6, Location = "vip", IsActive = true, Description = "Окрема VIP зона з видом на сцену" }
            );
            
            // ===================== БРОНЮВАННЯ =====================
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.CustomerPhone).IsRequired().HasMaxLength(20);
                entity.Property(r => r.CustomerEmail).HasMaxLength(100);
                entity.Property(r => r.Time).IsRequired().HasMaxLength(10);
                entity.Property(r => r.Notes).HasMaxLength(500);
                entity.Property(r => r.Status).HasMaxLength(20);
                
                entity.HasOne(r => r.Table)
                    .WithMany(t => t.Reservations)
                    .HasForeignKey(r => r.TableId)
                    .OnDelete(DeleteBehavior.Restrict);
                
                entity.HasIndex(r => new { r.Date, r.Time, r.TableId });
                entity.HasIndex(r => r.CustomerPhone);
                entity.HasIndex(r => r.Date);
                entity.HasIndex(r => r.Status);
            });
            
            // ===================== КОРИСТУВАЧІ =====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);
                entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
                entity.Property(u => u.Password).IsRequired().HasMaxLength(100);
                entity.Property(u => u.Role).IsRequired().HasMaxLength(20);
                entity.HasIndex(u => u.Username).IsUnique();
            });
            
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", Password = "admin123", Role = "admin" },
                new User { Id = 2, Username = "manager", Password = "manager123", Role = "manager" },
                new User { Id = 3, Username = "user", Password = "user123", Role = "user" }
            );
            
            // ===================== ВІДГУКИ =====================
            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.CustomerName).IsRequired().HasMaxLength(100);
                entity.Property(r => r.Rating).IsRequired();
                entity.Property(r => r.Comment).IsRequired().HasMaxLength(1000);
                entity.Property(r => r.CreatedAt).IsRequired();
                entity.HasIndex(r => r.IsApproved);
                entity.HasIndex(r => r.Rating);
            });
            
            modelBuilder.Entity<Review>().HasData(
                new Review { Id = 1, CustomerName = "Олена Петренко", Rating = 5, Comment = "Чудовий ресторан! Дуже смачна кухня, привітний персонал. Особливо сподобався стейк та тірамісу. Обов'язково прийду ще!", CreatedAt = DateTime.Now.AddDays(-5), IsApproved = true },
                new Review { Id = 2, CustomerName = "Іван Коваленко", Rating = 4, Comment = "Гарна атмосфера, смачна їжа. Єдине - довго чекали на замовлення. В іншому все супер!", CreatedAt = DateTime.Now.AddDays(-3), IsApproved = true },
                new Review { Id = 3, CustomerName = "Марія Шевченко", Rating = 5, Comment = "Найкращий ресторан у місті! VIP зона просто казка. Дякую за чудовий вечір!", CreatedAt = DateTime.Now.AddDays(-2), IsApproved = true },
                new Review { Id = 4, CustomerName = "Андрій Мельник", Rating = 5, Comment = "Стейк танув у роті. Дуже затишно, приємна музика. Рекомендую!", CreatedAt = DateTime.Now.AddDays(-1), IsApproved = true },
                new Review { Id = 5, CustomerName = "Тетяна Лисенко", Rating = 4, Comment = "Гарне місце для романтичної вечері. Ціни трохи високі, але воно того варте.", CreatedAt = DateTime.Now.AddDays(-1), IsApproved = true }
            );
            
            // ===================== МЕНЮ =====================
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(m => m.Id);
                entity.Property(m => m.Name).IsRequired().HasMaxLength(100);
                entity.Property(m => m.Category).IsRequired().HasMaxLength(50);
                entity.Property(m => m.Price).IsRequired().HasColumnType("decimal(18,2)");
                entity.Property(m => m.Description).HasMaxLength(500);
                entity.Property(m => m.ImageUrl).HasMaxLength(500);
                entity.HasIndex(m => m.Category);
                entity.HasIndex(m => m.IsAvailable);
                entity.HasIndex(m => m.IsPopular);
            });
            
            modelBuilder.Entity<MenuItem>().HasData(
                // Закуски
                new MenuItem { Id = 1, Name = "Грецький салат", Category = "starter", Price = 120, Description = "Свіжі овочі, оливки, фета, оливкова олія", IsAvailable = true, IsPopular = true, Calories = 280, PreparationTime = 10 },
                new MenuItem { Id = 2, Name = "Карпачо з яловичини", Category = "starter", Price = 180, Description = "Тонко нарізана яловичина з пармезаном та руколою", IsAvailable = true, IsPopular = false, Calories = 320, PreparationTime = 12 },
                new MenuItem { Id = 3, Name = "Брускети з томатами", Category = "starter", Price = 95, Description = "Хрусткий хліб з томатами, часником та базиліком", IsAvailable = true, IsPopular = true, Calories = 210, PreparationTime = 8 },
                
                // Основні страви
                new MenuItem { Id = 4, Name = "Цезар з куркою", Category = "main", Price = 185, Description = "Свіжий салат з куркою гриль, сиром пармезан", IsAvailable = true, IsPopular = true, Calories = 450, PreparationTime = 15 },
                new MenuItem { Id = 5, Name = "Карбонара", Category = "main", Price = 210, Description = "Паста з беконом, яйцем та сиром пармезан", IsAvailable = true, IsPopular = true, Calories = 580, PreparationTime = 20 },
                new MenuItem { Id = 6, Name = "Стейк з яловичини", Category = "main", Price = 450, Description = "Яловичий стейк з овочами гриль та соусом", IsAvailable = true, IsPopular = true, Calories = 720, PreparationTime = 25 },
                new MenuItem { Id = 7, Name = "Лосось на грилі", Category = "main", Price = 380, Description = "Свіжий лосось з лимоном та запеченими овочами", IsAvailable = true, IsPopular = true, Calories = 520, PreparationTime = 22 },
                new MenuItem { Id = 8, Name = "Ризото з морепродуктами", Category = "main", Price = 340, Description = "Італійський ризото з креветками, мідіями та кальмарами", IsAvailable = true, IsPopular = false, Calories = 610, PreparationTime = 25 },
                
                // Десерти
                new MenuItem { Id = 9, Name = "Тірамісу", Category = "dessert", Price = 95, Description = "Класичний італійський десерт з маскарпоне", IsAvailable = true, IsPopular = true, Calories = 320, PreparationTime = 10 },
                new MenuItem { Id = 10, Name = "Чізкейк Нью-Йорк", Category = "dessert", Price = 85, Description = "Ніжний чізкейк з ягідним соусом", IsAvailable = true, IsPopular = true, Calories = 380, PreparationTime = 10 },
                new MenuItem { Id = 11, Name = "Шоколадний фондан", Category = "dessert", Price = 110, Description = "Десерт з рідкою шоколадною начинкою", IsAvailable = true, IsPopular = true, Calories = 450, PreparationTime = 12 },
                
                // Напої
                new MenuItem { Id = 12, Name = "Мохіто", Category = "drink", Price = 85, Description = "Освіжаючий напій з м'ятою, лаймом та содовою", IsAvailable = true, IsPopular = true, Calories = 120, PreparationTime = 5 },
                new MenuItem { Id = 13, Name = "Лимонад домашній", Category = "drink", Price = 70, Description = "Домашній лимонад з лимоном, м'ятою та медом", IsAvailable = true, IsPopular = true, Calories = 95, PreparationTime = 5 },
                new MenuItem { Id = 14, Name = "Кава Американо", Category = "drink", Price = 45, Description = "Класична чорна кава", IsAvailable = true, IsPopular = true, Calories = 5, PreparationTime = 3 },
                new MenuItem { Id = 15, Name = "Капучино", Category = "drink", Price = 55, Description = "Кава з ніжною молочною пінкою", IsAvailable = true, IsPopular = true, Calories = 80, PreparationTime = 4 },
                new MenuItem { Id = 16, Name = "Просекко", Category = "drink", Price = 180, Description = "Італійське ігристе вино", IsAvailable = true, IsPopular = true, Calories = 150, PreparationTime = 2 },
                
                // Спеціальні пропозиції
                new MenuItem { Id = 17, Name = "Романтичний вечір", Category = "special", Price = 890, Description = "Стейк, лосось, пляшка вина та десерт на двох", IsAvailable = true, IsPopular = true, Calories = 0, PreparationTime = 45 },
                new MenuItem { Id = 18, Name = "Бізнес-ланч", Category = "special", Price = 150, Description = "Суп, салат, основна страва та напій (12:00-16:00)", IsAvailable = true, IsPopular = true, Calories = 650, PreparationTime = 20 }
            );
        }
    }
}