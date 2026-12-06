using System;
using System.Threading.Tasks;
using NUnit.Framework;
using Sample.Services;

namespace Sample.Tests
{
    public class TankServiceTests
    {
        [Test]
        public void GetTankAsync_RejectsNonPositiveIds()
        {
            var service = new TankService(null);
            Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.GetTankAsync(0));
        }
    }
}
