using System;

namespace Sample.RestApi.Interface
{
    public class TankDto
    {
        public int TankId { get; set; }
        public string SerialNumber { get; set; }
        public decimal CapacityLitres { get; set; }
        public DateTime? LastReadingUtc { get; set; }
    }
}
