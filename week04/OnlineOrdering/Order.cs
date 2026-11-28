using System;
using System.Collections.Generic;
using System.Text;

public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        -_products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public double GetTotalCost()
    {
        double productsTotal = 0;
        foreach (Product product in _products)
        {
            productsTotal += product.GetTotalCost();
        }

        double shippingCost = _customer.LivesInUsa() ? 5.0 : 35.0;
        return productsTotal + shippingCost;
    }

    public string GetPackingLabel()
    {
        StringBuilder labelBuilder = new StringBuilder();
        labelBuilder.AppendLine("Packing Label:");

        foreach (Product product in _products)
        {
            labelBuilder.AppendLine($"- {product.GetName()} (ID: {product.GetProductId()}) x{product.GetQuantity()}");
        }

        return labelBuilder.ToString().TrimEnd();
    }

    public string GetShippingLabel()
    {
        return $"Shipping Label:\n{_customer.GetShippingInfo()}";
    }
}