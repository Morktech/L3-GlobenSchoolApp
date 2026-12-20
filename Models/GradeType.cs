using System;
using System.Collections.Generic;

namespace L3_GlobenSchoolApp.Models;

public partial class GradeType
{
    public int GradeTypeId { get; set; }

    public string GradeValue { get; set; } = null!;

    public virtual ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
