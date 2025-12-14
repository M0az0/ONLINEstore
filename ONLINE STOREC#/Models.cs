using System;

namespace SimpleStore
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        public Product(int id, string name, double price, int stock)
        {
            Id = id;
            Name = name;
            Price = price;
            Stock = stock;
        }

        public override string ToString()
        {
            return $"{Name} - ${Price:F2} (Stock: {Stock})";
        }
    }

    public class CartItem
    {
        public Product ProductInfo { get; set; }
        public int Quantity { get; set; }

        public CartItem(Product product, int qty)
        {
            ProductInfo = product;
            Quantity = qty;
        }

        public double GetTotal()
        {
            return ProductInfo.Price * Quantity;
        }

        public override string ToString()
        {
            return $"{Quantity} x {ProductInfo.Name} = ${GetTotal():F2}";
        }
    }

    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; }

        public User(string username, string password, bool isAdmin)
        {
            Username = username;
            Password = password;
            IsAdmin = isAdmin;
        }
    }
}