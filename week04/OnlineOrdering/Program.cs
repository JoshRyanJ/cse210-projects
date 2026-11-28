using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        Address domesticAddress = new Address("418 Elm Street", "Provo", "UT", "USA");
        Customer domesticCustomer = new Customer("Hannah Miller", domesticAddress);
        Order firstOrder = new Order(domesticCustomer);
        firstOrder.AddProduct(new Product("Wireless Mouse", "PRD-101", 24.50, 1));
        firstOrder.AddProduct(new Product("USB-C Hub", "PRD-204", 39.00, 2));
        firstOrder.AddProduct(new Product("Desk Mat", "PRD-309", 18.00, 1));
        orders.Add(firstOrder);

        Address internationalAddress = new Address("27 Independence Avenue", "Accra", "Greater Accra", "Ghana");
        Customer internationalCustomer = new Customer("Kofi Mensah", internationalAddress);
        Order secondOrder = new Order(internationalCustomer);
        secondOrder.AddProduct(new Product("Mechanical Keyboard", "PRD-115", 75.00, 1));
        secondOrder.AddProduct(new Product("Webcam Cover Pack", "PRD-402", 8.50, 3));
        secondOrder.AddProduct(new Product("Laptop Stand", "PRD-510", 32.00, 1));
        orders.Add(secondOrder);

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"=== Order {orderNumber} ===");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"Total Cost: ${order.GetTotalCost():F2}");
            Console.WriteLine();
            orderNumber++;
        }
    }
}