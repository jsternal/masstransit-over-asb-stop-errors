using System;

namespace Sample.RestApi.Interface
{
    public class TankReadingDto
    {
        public long TankReadingId { get; set; }
        public decimal LevelLitres { get; set; }
        public DateTime TakenUtc { get; set; }
        public string TakenBy { get; set; }
    }
}
