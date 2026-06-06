using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace VKDPLogistic.Models
{
    public class Vehicle
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(20)]
        public string LicensePlate { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Brand { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Model { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Category { get; set; } = string.Empty; // Самосвал, Фургон, Тягач, Спецтехника

        public decimal CurrentMileage { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "В работе";

        public bool IsActive { get; set; } = true;

        // Навигационные свойства: связь с рейсами, заправками и ТО
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
        public ICollection<FuelRecord> FuelRecords { get; set; } = new List<FuelRecord>();
        public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
        [NotMapped]
        public string MaintenanceStatus { get; set; } = "";
    }
}
