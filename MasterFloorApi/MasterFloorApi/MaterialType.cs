using System;
using System.Collections.Generic;

namespace MasterFloorApi;

public partial class MaterialType
{
    public int IdMaterialType { get; set; }

    public string TypeOfMaterial { get; set; } = null!;

    public decimal PercentageOfDefectiveMaterial { get; set; }

    public virtual ICollection<ProductMaterialType> ProductMaterialTypes { get; set; } = new List<ProductMaterialType>();
}
