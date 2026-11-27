using System;
using System.Collections.Generic;

namespace EF55618Api.Data.Entities;

public partial class Batch
{
    public int BatchId { get; set; }

    public DateTime StartDate { get; set; }

    public decimal TuitionFee { get; set; }

    public string CurrentEnrollmentStatus { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
