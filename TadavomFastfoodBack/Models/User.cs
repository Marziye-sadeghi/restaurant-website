using System;
using System.Collections.Generic;

namespace TadavomFastfoodBack.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? VerificationCode { get; set; }

    public bool? IsActive { get; set; }

    public string? UserRole { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<TableReservation> TableReservations { get; set; } = new List<TableReservation>();
}
