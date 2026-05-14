using System;
using System.Collections.Generic;

namespace MasterFloor.Models;

public partial class ProductType
{
    public int IdProductType { get; set; }

    public string TypeOfProduct { get; set; } = null!;

    public decimal ProductTypeCoefficient { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
