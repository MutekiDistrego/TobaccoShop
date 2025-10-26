 using System;
 using System.Collections.Generic;
 using System.IO;
 using System.Linq;
 using System.Net.Http;
 using System.Threading;
 using System.Threading.Tasks;
using TobaccoShopPaymant.Domain.Entities;

public class Clients
{
    public long Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? Phone { get; set; } // string? Phone (nullable)
    public DateTime CreatedAt { get; set; }
    public bool IsDeleted { get; set; }

    // Навігаційна властивість
    public ICollection<Orders> Order { get; set; } = new List<Orders>();
}
