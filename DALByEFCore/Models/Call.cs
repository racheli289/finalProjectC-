using System;
using System.Collections.Generic;

namespace DALByEFCore.Models;

public partial class Call
{
    public int CallId { get; set; }

    public string? Description { get; set; }

    public int? CategoryId { get; set; }

    public string? FullAddress { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public DateTime? OpenTime { get; set; }

    public int? IdVolunteer { get; set; }

    public DateTime TargeTime { get; set; }

    public virtual Category? Category { get; set; }

    public virtual User? IdVolunteerNavigation { get; set; }
}
