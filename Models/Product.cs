using System;
using System.Collections.Generic;

namespace WebShop.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    public int CategoryId { get; set; }

    public string? ImageUrl { get; set; }

    public string? Description { get; set; }

    public virtual Category Category { get; set; } = null!;
    public bool IsActive { get; set; }


    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
