using SmsTest.Application.Common;
using SmsTest.Application.Orders;
using SmsTest.Domain.Menu;
using SmsTest.Domain.Orders;
using SmsTest.Tests.Fakes;

namespace SmsTest.Tests.Application
{
    [TestClass]
    public class OrderServiceTests
    {
        private static readonly IReadOnlyCollection<MenuItem> Menu = new[]
        {
            new MenuItem("5979224", "A1004292", "Каша гречневая", 50m, false, "ПРОИЗВОДСТВО\\Гарниры", new[] { "57890975627974236429" }),
            new MenuItem("9084246", "A1004293", "Конфеты Коровка", 300m, true, "ДЕСЕРТЫ\\Развес", Array.Empty<string>())
        };

        [TestMethod]
        public void CreateOrder_ResolveArticleToMenuItemId()
        {
            OrderService service = CreateService();

            Result<Order> result = service.CreateOrder("A1004292:1;A1004293:0.408", Menu);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(2, result.Value.Items.Count);
            Assert.AreEqual(1m, result.Value.Items.Single(item => item.MenuItemId == "5979224").Quantity.Value);
            Assert.AreEqual(0.408m, result.Value.Items.Single(item => item.MenuItemId == "9084246").Quantity.Value);
        }

        [TestMethod]
        public void CreateOrder_AcceptCommaAsDecimalSeparator()
        {
            OrderService service = CreateService();

            Result<Order> result = service.CreateOrder("A1004293:0,408", Menu);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(0.408m, result.Value.Items.Single().Quantity.Value);
        }

        [TestMethod]
        [DataRow("A1000000:1")]
        [DataRow("A1004292")]
        [DataRow("A1004292:абв")]
        [DataRow("A1004292:0")]
        [DataRow("A1004292:1;A1004292:2")]
        [DataRow("")]
        public void CreateOrder_Fail_InputIsInvalid(string input)
        {
            OrderService service = CreateService();

            Result<Order> result = service.CreateOrder(input, Menu);

            Assert.IsTrue(result.IsFailure);
            Assert.AreNotEqual(0, result.Errors.Count);
        }

        [TestMethod]
        public void CreateOrder_ReportEveryInvalidPosition()
        {
            OrderService service = CreateService();

            Result<Order> result = service.CreateOrder("A1000000:1;A1004292:0", Menu);

            Assert.AreEqual(2, result.Errors.Count);
        }

        [TestMethod]
        public void CreateOrder_IgnoreTrailingSeparator()
        {
            OrderService service = CreateService();

            Result<Order> result = service.CreateOrder("A1004292:2;", Menu);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(1, result.Value.Items.Count);
        }

        private static OrderService CreateService()
        {
            return new OrderService(new FakeSmsApiClient());
        }
    }
}
