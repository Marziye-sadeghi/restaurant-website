using System;
using System.Collections.Generic;

namespace TadavomFastfoodBack.Models;

public partial class TableReservation
{
    public int ReservationId { get; set; }

    public int? UserId { get; set; }

    public int? TableId { get; set; }

    public int GuestCount { get; set; }

    public DateOnly ReservationDate { get; set; }

    public TimeOnly ReservationTime { get; set; }

    public string? Description { get; set; }

    public string? Status { get; set; }

    public virtual Table? Table { get; set; }

    public virtual User? User { get; set; }
}
