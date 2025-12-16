using System;
using System.Collections.Generic;

namespace WebShop.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PasswordHash { get; set; } = null!;

    public string? Phone { get; set; }

    public bool IsActive { get; set; }
    public string Role { get; set; } = "User";


    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
