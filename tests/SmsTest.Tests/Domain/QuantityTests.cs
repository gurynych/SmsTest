using SmsTest.Domain.Common;
using SmsTest.Domain.Orders;

namespace SmsTest.Tests.Domain
{
    [TestClass]
    public class QuantityTests
    {
        [TestMethod]
        [DataRow(0)]
        [DataRow(-1)]
        [DataRow(-1000)]
        public void Constructor_Throw_ValueIsNotPositive(int value)
        {
            Action act = () => _ = new Quantity(value);

            Assert.Throws<DomainException>(act);
        }
    }
}
