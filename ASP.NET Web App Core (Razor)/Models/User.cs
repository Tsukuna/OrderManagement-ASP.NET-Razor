using System;
using System.Collections.Generic;

namespace ASP.NET_Web_App_Core__Razor_.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public bool IsLocked { get; set; }

    public string Role { get; set; } = null!;

    public DateTime CreatedDate { get; set; }

    public DateTime? LastLoginDate { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
