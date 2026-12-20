using System;
using System.Collections.Generic;

namespace L3_GlobenSchoolApp.Models;

public partial class Class
{
    public int ClassId { get; set; }

    public int StaffId { get; set; }

    public string Name { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
