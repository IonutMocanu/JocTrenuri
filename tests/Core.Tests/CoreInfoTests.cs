using NUnit.Framework;
using TrenCore;

namespace Core.Tests
{
    public class CoreInfoTests
    {
        [Test]
        public void Version_Is_0_1_0()
        {
            Assert.That(CoreInfo.Version, Is.EqualTo("0.1.0"));
        }
    }
}
