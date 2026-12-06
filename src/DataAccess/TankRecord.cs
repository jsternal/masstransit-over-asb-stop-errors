using System;

namespace Sample.DataAccess
{
    public class TankRecord
    {
        public int TankId { get; set; }
        public string SerialNumber { get; set; }
        public decimal CapacityLitres { get; set; }
        public int SiteId { get; set; }
        public DateTime? LastReadingUtc { get; set; }
    }
}
