using System;
using System.Collections.Generic;

namespace MasterFloor.Models;

public partial class ProductMaterialType
{
    public int IdProductMaterialType { get; set; }

    public int MaterialTypeFk { get; set; }

    public int ProductFk { get; set; }

    public virtual MaterialType MaterialTypeFkNavigation { get; set; } = null!;

    public virtual Product ProductFkNavigation { get; set; } = null!;
}
