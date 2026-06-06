using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace VKDPLogistic.Models
{
    public class ServiceType
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // ТО-1, ТО-2, Замена масла, Ремонт ходовой

        [MaxLength(50)]
        public string UnitOfMeasure { get; set; } = string.Empty; // км, мес, разово

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty; // Описание работ

        // Интервалы для напоминаний (Шаг 6)
        public int? IntervalKm { get; set; } // Например: 10000 км
        public int? IntervalMonths { get; set; } // Например: 6 месяцев

        // Навигационное свойство (связь с записями ТО)
        public virtual ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    }
}
