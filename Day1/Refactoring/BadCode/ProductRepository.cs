using System;
using System.Collections.Generic;
using System.Linq;

namespace BadCode;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsAvailable { get; set; }
}

public class ProductRepository
{
    private readonly List<Product> _products = new();

    public ProductRepository()
    {
        _products.Add(new Product { Id = 1, Name = "Laptop", Price = 999.99m, Stock = 10, IsAvailable = true });
        _products.Add(new Product { Id = 2, Name = "Phone", Price = 499.99m, Stock = 20, IsAvailable = true });
        _products.Add(new Product { Id = 3, Name = "Headphones", Price = 99.99m, Stock = 0, IsAvailable = false });
    }

    public List<Product> GetAllProducts()
    {
        return _products
            .Select(p => new Product
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable
            })
            .ToList();
    }

    public void AddProduct(Product product)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));
        if (string.IsNullOrWhiteSpace(product.Name)) throw new ArgumentException("Product name is required.", nameof(product));
        if (_products.Any(p => p.Id == product.Id)) throw new InvalidOperationException($"Product with ID {product.Id} already exists.");

        product.IsAvailable = product.Stock > 0;
        _products.Add(product);
    }

    public bool UpdateProduct(Product product)
    {
        if (product is null) throw new ArgumentNullException(nameof(product));

        var existingProduct = _products.FirstOrDefault(p => p.Id == product.Id);
        if (existingProduct is null)
        {
            return false;
        }

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.Stock = product.Stock;
        existingProduct.IsAvailable = product.Stock > 0;

        return true;
    }

    public bool DeleteProduct(int id)
    {
        return _products.RemoveAll(p => p.Id == id) > 0;
    }

    public List<Product> SearchProducts(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new List<Product>();
        }

        return _products
            .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Product> GetAvailableProducts()
    {
        return _products.Where(p => p.Stock > 0).ToList();
    }

    public decimal GetTotalInventoryValue()
    {
        return _products.Sum(p => p.Price * p.Stock);
    }
}