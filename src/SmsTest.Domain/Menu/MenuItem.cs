using SmsTest.Domain.Common;

namespace SmsTest.Domain.Menu
{
    public sealed class MenuItem
    {
        public string Id { get; private set; } = string.Empty;

        public string Article { get; private set; } = string.Empty;

        public string Name { get; private set; } = string.Empty;

        public decimal Price { get; private set; }

        public bool IsWeighted { get; private set; }

        public string FullPath { get; private set; } = string.Empty;

        public string[] Barcodes { get; private set; } = Array.Empty<string>();

        private MenuItem()
        {
        }

        /// <exception cref="DomainException">Обязательное поле пустое либо цена отрицательная.</exception>
        public MenuItem(string id, string article, string name, decimal price, bool isWeighted, string fullPath, IReadOnlyCollection<string>? barcodes)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new DomainException("Идентификатор блюда обязателен.");
            }

            if (string.IsNullOrWhiteSpace(article))
            {
                throw new DomainException("Артикул блюда обязателен.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainException("Название блюда обязательно.");
            }

            if (price < 0)
            {
                throw new DomainException("Цена блюда не может быть отрицательной.");
            }

            Id = id;
            Article = article;
            Name = name;
            Price = price;
            IsWeighted = isWeighted;
            FullPath = fullPath ?? string.Empty;
            Barcodes = barcodes?.ToArray() ?? Array.Empty<string>();
        }
    }
}
