using System;
using System.Collections.Generic;

namespace MasterFloor.Models;

public partial class Product
{
    public int IdProduct { get; set; }

    public int TypeOfProductFk { get; set; }

    public string Article { get; set; } = null!;

    public decimal MinimumCostForPartner { get; set; }

    public string NameOfProduct { get; set; } = null!;

    public virtual ICollection<PartnerProduct> PartnerProducts { get; set; } = new List<PartnerProduct>();

    public virtual ICollection<ProductMaterialType> ProductMaterialTypes { get; set; } = new List<ProductMaterialType>();

    public virtual ProductType TypeOfProductFkNavigation { get; set; } = null!;
}
