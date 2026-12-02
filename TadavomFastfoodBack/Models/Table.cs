using System;
using System.Collections.Generic;

namespace TadavomFastfoodBack.Models;

public partial class Table
{
    public int TableId { get; set; }

    public int TableNumber { get; set; }

    public int Capacity { get; set; }

    public string? Location { get; set; }

    public virtual ICollection<TableReservation> TableReservations { get; set; } = new List<TableReservation>();
}
