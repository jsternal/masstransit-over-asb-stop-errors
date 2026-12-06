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

        [Test]
        public void DescribeCapacity_SaysNeverWhenUnread()
        {
            var service = new TankService(null);
            var text = service.DescribeCapacity(new Sample.DataAccess.TankRecord { CapacityLitres = 5m });
            Assert.That(text, Does.EndWith("never"));
        }
    }
}
