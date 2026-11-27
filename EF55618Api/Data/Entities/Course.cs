using System;
using System.Collections.Generic;

namespace EF55618Api.Data.Entities;

public partial class Course
{
    public int CourseCode { get; set; }

    public string CourseTitle { get; set; } = null!;

    public int TotalDurationHours { get; set; }

    public int BatchId { get; set; }

    public virtual Batch Batch { get; set; } = null!;
}
