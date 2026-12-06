using NUnit.Framework;
using Sample.RestApi.Interface;

namespace Sample.Tests
{
    public class TankReadingDtoTests
    {
        [Test]
        public void NewDto_HasNoReader()
        {
            Assert.That(new TankReadingDto().TakenBy, Is.Null);
        }
    }
}
