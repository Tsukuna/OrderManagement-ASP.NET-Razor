using System;
using System.Collections.Generic;

namespace ASP.NET_Web_App_Core__Razor_.Models;

public partial class Item
{
    public int ItemId { get; set; }

    public string ItemName { get; set; } = null!;

    public string? Size { get; set; }

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public int StockQuantity { get; set; }

    public DateTime CreatedDate { get; set; }

    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
}
