using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace VKDPLogistic.Models
{
    public class FuelRecord
    {
        [Key]
        public int IdentificationNumber { get; set; }

        public int TripIdentificationNumber { get; set; }
        public Trip Trip { get; set; } = null!;

        public DateTime RecordDate { get; set; } = DateTime.Now;

        public decimal LitersAdded { get; set; }
        public decimal OdometerReading { get; set; }
        public decimal PricePerLiter { get; set; }

        // ⚙️ Вычисляемое свойство. Не сохраняется в БД.
        // Рассчитывается при чтении для отображения в отчётах и UI
        public decimal TotalCost => LitersAdded * PricePerLiter;
    }
}
