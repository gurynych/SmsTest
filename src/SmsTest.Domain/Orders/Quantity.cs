using SmsTest.Domain.Common;

namespace SmsTest.Domain.Orders
{
    public sealed class Quantity : ValueObject
    {
        public decimal Value { get; }

        public Quantity(decimal value)
        {
            if (value <= 0)
            {
                throw new DomainException("Количество должно быть больше нуля.");
            }

            Value = value;
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Value;
        }
    }
}
