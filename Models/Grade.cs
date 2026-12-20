using System;
using System.Collections.Generic;

namespace L3_GlobenSchoolApp.Models;

public partial class Grade
{
    public int StudentId { get; set; }

    public int CourseId { get; set; }

    public int StaffId { get; set; }

    public DateOnly GradeDate { get; set; }

    public int GradeTypeId { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual GradeType GradeType { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;

    public virtual Student Student { get; set; } = null!;
}
