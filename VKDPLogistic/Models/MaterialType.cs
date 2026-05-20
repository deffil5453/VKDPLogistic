using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace VKDPLogistic.Models
{
    public class MaterialType
    {
        [Key]
        public int IdentificationNumber { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty; // Щепа, Брус, ДСП, Готовая мебель

        public string UnitOfMeasure { get; set; } = string.Empty; // т, м³, шт

        // Справочник материалов участвует во многих рейсах
        public ICollection<Trip> Trips { get; set; } = new List<Trip>();
    }
}
