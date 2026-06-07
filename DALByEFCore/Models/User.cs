using System;
using System.Collections.Generic;

namespace DALByEFCore.Models;

public partial class User
{
    public int VolunteerId { get; set; }

    public string Idnumber { get; set; } = null!;

    public string FullName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string Password { get; set; } = null!;

    public string? Address { get; set; }

    public double? Longitude { get; set; }

    public double? Latitude { get; set; }

    public bool Role { get; set; }

    public double? MaxDistance { get; set; }

    public int? DistanceType { get; set; }

    public virtual ICollection<Call> Calls { get; set; } = new List<Call>();
}
