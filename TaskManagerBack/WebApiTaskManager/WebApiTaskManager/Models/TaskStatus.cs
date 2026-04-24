using System;
using System.Collections.Generic;

namespace WebApiTaskManager.Models;

public partial class TaskStatus
{
    public byte IdTaskStatus { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime CreateDate { get; set; }

    public bool Active { get; set; }

    public virtual ICollection<Tasks> Tasks { get; set; } = new List<Tasks>();
}
