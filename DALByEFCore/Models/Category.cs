using System;
using System.Collections.Generic;

namespace DALByEFCore.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public int CategoryName { get; set; }

    public virtual ICollection<Call> Calls { get; set; } = new List<Call>();
}
