using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using VKDPLogistic.Models;

namespace VKDPLogistic.Data
{
    public class ProgramDbContext : DbContext
    {
        public ProgramDbContext()
        {
            Database.EnsureCreated();
        }

        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<FuelRecord> FuelRecords { get; set; }
        public DbSet<MaintenanceRecord> MaintenanceRecords { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<ServiceType> ServiceTypes { get; set; }

        // === Настройка строки подключения ===
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // ✅ LocalDB для разработки. При переносе на другой ПК можно заменить на SQLite или вынести в appsettings.json
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=VKDPLogisticsDB;Trusted_Connection=True;MultipleActiveResultSets=True;");
        }

        // === Настройка связей и начальных данных ===
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔗 1. Настройка внешних ключей и поведения при удалении
            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Driver)
                .WithMany(d => d.Trips)
                .HasForeignKey(t => t.DriverIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict); // Запрет удаления водителя, если есть рейсы

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Vehicle)
                .WithMany(v => v.Trips)
                .HasForeignKey(t => t.VehicleIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.MaterialType)
                .WithMany(m => m.Trips)
                .HasForeignKey(t => t.MaterialTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FuelRecord>()
                .HasOne(f => f.Trip)
                .WithMany(t => t.FuelRecords)
                .HasForeignKey(f => f.TripIdentificationNumber)
                .OnDelete(DeleteBehavior.Cascade); // При удалении рейса удаляются все записи топлива

            modelBuilder.Entity<MaintenanceRecord>()
                .HasOne(m => m.Vehicle)
                .WithMany(v => v.MaintenanceRecords)
                .HasForeignKey(m => m.VehicleIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleIdentificationNumber)
                .OnDelete(DeleteBehavior.Restrict);

            // 📥 2. Начальное заполнение (сидирование)
            modelBuilder.Entity<Role>().HasData(
                new Role { IdentificationNumber = 1, RoleName = "Администратор" },
                new Role { IdentificationNumber = 2, RoleName = "Диспетчер" },
                new Role { IdentificationNumber = 3, RoleName = "Бухгалтер" }
            );
            // Конфигурация справочника видов работ ТО
            modelBuilder.Entity<ServiceType>(entity =>
            {
                entity.HasKey(e => e.IdentificationNumber);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UnitOfMeasure).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(200);

                // ✅ Связь с MaintenanceRecord (один вид работ → много записей ТО)
                entity.HasMany(e => e.MaintenanceRecords)
                      .WithOne(m => m.ServiceType)
                      .HasForeignKey(m => m.ServiceTypeId)
                      .OnDelete(DeleteBehavior.Restrict); // ✅ При удалении вида работ не удаляем записи ТО, а обнуляем ссылку
            });
            modelBuilder.Entity<User>().HasData(
                new User { IdentificationNumber = 1, Login = "admin", PasswordHash = "admin123", RoleIdentificationNumber = 1, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) },
                new User { IdentificationNumber = 2, Login = "dispatcher", PasswordHash = "123456", RoleIdentificationNumber = 2, IsActive = true, CreatedAt = new DateTime(2024, 1, 1) }
            );
            modelBuilder.Entity<ServiceType>().HasData(
                new ServiceType { IdentificationNumber = 1, Name = "ТО-1", UnitOfMeasure = "км", Description = "Плановое техническое обслуживание №1", IntervalKm = 10000, IntervalMonths = 6 },
                new ServiceType { IdentificationNumber = 2, Name = "ТО-2", UnitOfMeasure = "км", Description = "Расширенное техническое обслуживание №2", IntervalKm = 20000, IntervalMonths = 12 },
                new ServiceType { IdentificationNumber = 3, Name = "Замена масла", UnitOfMeasure = "разово", Description = "Замена моторного масла и фильтра", IntervalKm = 15000, IntervalMonths = 12 },
                new ServiceType { IdentificationNumber = 4, Name = "Диагностика", UnitOfMeasure = "разово", Description = "Компьютерная диагностика систем" },
                new ServiceType { IdentificationNumber = 5, Name = "Ремонт ходовой", UnitOfMeasure = "разово", Description = "Ремонт подвески, рулевого управления" }
            );
            modelBuilder.Entity<MaterialType>().HasData(
                new MaterialType { IdentificationNumber = 1, Name = "Щепа древесная", UnitOfMeasure = "т" },
                new MaterialType { IdentificationNumber = 2, Name = "Пиломатериалы (брус)", UnitOfMeasure = "м³" },
                new MaterialType { IdentificationNumber = 3, Name = "ДСП/МДФ плиты", UnitOfMeasure = "шт" },
                new MaterialType { IdentificationNumber = 4, Name = "Готовая мебель", UnitOfMeasure = "комплект" }
            );

            modelBuilder.Entity<Vehicle>().HasData(
                new Vehicle { IdentificationNumber = 1, LicensePlate = "А 123 МВ 61", Brand = "КАМАЗ", Model = "65225", Category = "Самосвал", CurrentMileage = 145200.5m, Status = "В работе", IsActive = true },
                new Vehicle { IdentificationNumber = 2, LicensePlate = "В 456 ОР 61", Brand = "ГАЗель", Model = "NEXT", Category = "Фургон", CurrentMileage = 82300.0m, Status = "На ТО", IsActive = true }
            );

            modelBuilder.Entity<Driver>().HasData(
                new Driver { IdentificationNumber = 1, LastName = "Сидоров", FirstName = "Андрей", MiddleName = "Петрович", LicenseNumber = "77-XX-12345", Phone = "+79991234567", Department = "Автопарк №1", IsActive = true },
                new Driver { IdentificationNumber = 2, LastName = "Кузнецов", FirstName = "Иван", MiddleName = "Сергеевич", LicenseNumber = "78-YY-67890", Phone = "+79997654321", Department = "Автопарк №2", IsActive = true }
            );

            modelBuilder.Entity<Trip>().HasData(
                new Trip
                {
                    IdentificationNumber = 1,
                    DepartureTime = new DateTime(2024, 10, 15, 8, 0, 0),
                    ArrivalTime = new DateTime(2024, 10, 15, 17, 30, 0),
                    DriverIdentificationNumber = 1,
                    VehicleIdentificationNumber = 1,
                    StartLocation = "Цех переработки щепы",
                    EndLocation = "Котельная завода",
                    MaterialTypeId = 1,
                    Tonnage = 15.5m,
                    Purpose = "Внутризаводское перемещение",
                    Status = "Выполнен",
                    Notes = "Без задержек"
                },
                new Trip
                {
                    IdentificationNumber = 2,
                    DepartureTime = new DateTime(2024, 10, 20, 9, 0, 0),
                    ArrivalTime = null,
                    DriverIdentificationNumber = 2,
                    VehicleIdentificationNumber = 2,
                    StartLocation = "Склад готовой продукции",
                    EndLocation = "Ж/Д тупик №3",
                    MaterialTypeId = 4,
                    Tonnage = 8.0m,
                    Purpose = "Отгрузка на ж/д",
                    Status = "В пути",
                    Notes = "Ожидает разгрузки"
                }
            );

            modelBuilder.Entity<FuelRecord>().HasData(
                new FuelRecord
                {
                    IdentificationNumber = 1,
                    TripIdentificationNumber = 1,
                    RecordDate = new DateTime(2024, 10, 15, 17, 15, 0),
                    LitersAdded = 85.5m,
                    OdometerReading = 145312.0m,
                    PricePerLiter = 62.5m
                }
            );

            modelBuilder.Entity<MaintenanceRecord>().HasData(
                 new MaintenanceRecord
                 {
                     IdentificationNumber = 1,
                     VehicleIdentificationNumber = 2,
                     ServiceTypeId = 1,  // ✅ Ссылка на "ТО-1" из справочника
                     RecordDate = new DateTime(2024, 10, 20),
                     Type = "ТО-2",
                     Description = "Замена тормозных колодок, фильтров",
                     EstimatedCost = 15000.0m,
                     ActualCost = 14800.0m,
                     CompletionStatus = "Завершено"
                 },
                 new MaintenanceRecord
                 {
                     IdentificationNumber = 2,
                     VehicleIdentificationNumber = 1,
                     ServiceTypeId = 3,  // ✅ Ссылка на "Замена масла"
                     RecordDate = new DateTime(2024, 11, 5),
                     Type = "Замена масла",
                     Description = "Замена моторного масла 5W-40, фильтра",
                     EstimatedCost = 4500.0m,
                     ActualCost = 4200.0m,
                     CompletionStatus = "Завершено"
                 }
            );
        }

    }
}
