using System;
using NUnit.Framework;
using Sample.Services;

namespace Sample.Tests
{
    public class TankReadingServiceTests
    {
        [Test]
        public void RecordAsync_RejectsUnknownTank()
        {
            var service = new TankReadingService(new NoTanks(), null);
            Assert.ThrowsAsync<ArgumentException>(() => service.RecordAsync(1, 10m, DateTime.UtcNow, "test"));
        }
    }
}
