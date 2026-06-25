using System.Collections.Generic;

namespace Domain;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    // Один поставщик может поставлять много продуктов
    public ICollection<Product> Products { get; set; } = new List<Product>();
}