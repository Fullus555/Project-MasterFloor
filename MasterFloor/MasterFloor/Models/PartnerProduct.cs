using System;
using System.Collections.Generic;

namespace MasterFloor.Models;

public partial class PartnerProduct
{
    public int IdPartner { get; set; }

    public int ProductFk { get; set; }

    public int NameOfPartnerFk { get; set; }

    public int ProductQuantity { get; set; }

    public DateOnly SaleDate { get; set; }

    public virtual Partner NameOfPartnerFkNavigation { get; set; } = null!;

    public virtual Product ProductFkNavigation { get; set; } = null!;
}
