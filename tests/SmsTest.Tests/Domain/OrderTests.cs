using SmsTest.Domain.Common;
using SmsTest.Domain.Orders;

namespace SmsTest.Tests.Domain
{
    [TestClass]
    public class OrderTests
    {
        [TestMethod]
        public void AddItem_Throw_MenuItemIdIsDuplicated()
        {
            Order order = Order.Create();
            order.AddItem("5979224", new Quantity(1));

            Action act = () => order.AddItem("5979224", new Quantity(2));

            Assert.Throws<DomainException>(act);
        }

        [TestMethod]
        public void AddItem_KeepPositions()
        {
            Order order = Order.Create();

            order.AddItem("5979224", new Quantity(1));
            order.AddItem("9084246", new Quantity(0.408m));

            Assert.AreEqual(2, order.Items.Count);
            Assert.AreEqual(0.408m, order.Items.Single(item => item.MenuItemId == "9084246").Quantity.Value);
        }
    }
}
