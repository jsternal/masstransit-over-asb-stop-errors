using System;

namespace Sample.DataAccess
{
    public class TankReadingRecord
    {
        public long TankReadingId { get; set; }
        public int TankId { get; set; }
        public decimal LevelLitres { get; set; }
        public DateTime TakenUtc { get; set; }
        public string TakenBy { get; set; }
    }
}
