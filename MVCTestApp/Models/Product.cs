namespace MVCTestApp.Models
{
    public class Product
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public Product(string Name, decimal Price)
        {
            this.Id = Guid.NewGuid();

            if (string.IsNullOrWhiteSpace(Name))
            {
                throw new ArgumentException("Product name cannot be null or empty.", nameof(Name));
            }

            if (Name.Length > 100)
            {
                throw new ArgumentException(
                    "Product name cannot exceed 100 characters.",
                    nameof(Name)
                );
            }

            if (Price < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Price),
                    "Product price cannot be negative."
                );
            }

            this.Name = Name;
            this.Price = Price;
        }
    }
}
