    namespace CleanArchitecture.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price { get; private set; }
        public int Stock { get; private set; }

        public Product(string name, decimal price, int stock)
        {
            Id = Guid.NewGuid();
            Name = name;
            Price = price;
            Stock = stock;
        }

        public void Update(string name, decimal price, int stock)
        {
            SetName(name);
            SetPrice(price);
            SetStock(stock);
        }

        public void SetName(string newName)
        {
            if(string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Product name cannot be empty.");
            
            Name = newName;
        }

        public void SetPrice(decimal newPrice)
        {
            if(newPrice <= 0)
                throw new ArgumentException("Price cannot be negative.");
            
            Price = newPrice;
        }

        public void SetStock(int newStock)
        {
            if(newStock < 0)
                throw new ArgumentException("Price cannot be negative.");
            
            Stock = newStock;
        }
    }
}