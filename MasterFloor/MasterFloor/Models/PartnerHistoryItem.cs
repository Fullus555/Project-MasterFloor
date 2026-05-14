using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterFloor.Models;

public class PartnerHistoryItem
{
    public string ProductName { get; set; }

    public int ProductQuantity { get; set; }

    public DateOnly SaleDate { get; set; }
}
