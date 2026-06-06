using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace VKDPLogistic.Models
{
    public class MaintenanceRecord
    {
        [Key]
        public int IdentificationNumber { get; set; }

        public int VehicleIdentificationNumber { get; set; }
        public Vehicle Vehicle { get; set; } = null!;
        public int ServiceTypeId { get; set; }  // Nullable, так как старые записи могут быть без связи
        public ServiceType? ServiceType { get; set; }
        public DateTime RecordDate { get; set; } = DateTime.Now;

        [Required]
        [MaxLength(50)]
        public string Type { get; set; } = string.Empty; // ТО-1, ТО-2, Замена масла, Ремонт ходовой

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public decimal EstimatedCost { get; set; }
        public decimal ActualCost { get; set; }

        [Required]
        [MaxLength(20)]
        public string CompletionStatus { get; set; } = "Запланировано";
    }
}
