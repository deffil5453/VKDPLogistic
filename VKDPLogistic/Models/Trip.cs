using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace VKDPLogistic.Models
{
    public class Trip
    {
        [Key]
        public int IdentificationNumber { get; set; }

        public DateTime DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; } // Может быть null, если рейс ещё не завершён

        // 🔗 Внешние ключи с явным naming convention для EF Core
        public int DriverIdentificationNumber { get; set; }
        public Driver Driver { get; set; } = null!;

        public int VehicleIdentificationNumber { get; set; }
        public Vehicle Vehicle { get; set; } = null!;

        // 📍 Точки внутри завода или у клиента
        [Required]
        [MaxLength(100)]
        public string StartLocation { get; set; } = string.Empty; // Напр.: Пилоцех №1, Склад сырья

        [Required]
        [MaxLength(100)]
        public string EndLocation { get; set; } = string.Empty;   // Напр.: Ж/Д Разгрузочный путь, Клиент

        public int MaterialTypeId { get; set; }
        public MaterialType MaterialType { get; set; } = null!;

        public decimal Tonnage { get; set; } // Вес/объём груза
        public string Purpose { get; set; } = string.Empty; // Внутризаводское перемещение, Отгрузка на ж/д, Доставка

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Запланирован";

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        // Связь с фактическими затратами на топливо по конкретному рейсу
        public ICollection<FuelRecord> FuelRecords { get; set; } = new List<FuelRecord>();
    }
}
