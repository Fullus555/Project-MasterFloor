using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace MasterFloorApi;

public partial class Partner
{
    public int IdPartner { get; set; }

    public string TypeOfPartner { get; set; } = null!;

    public string NameOfPartner { get; set; } = null!;

    public string Director { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telephone { get; set; } = null!;

    public int Index { get; set; }

    public string Region { get; set; } = null!;

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public int HouseNumber { get; set; }

    public string Tin { get; set; } = null!;

    public int Rating { get; set; }
    [NotMapped]
    public int Discount { get; set; }

    public virtual ICollection<PartnerProduct> PartnerProducts { get; set; } = new List<PartnerProduct>();
}
