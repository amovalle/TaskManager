using System;
using System.Collections.Generic;

namespace WebApiTaskManager.Models;

public partial class Tasks
{
    public long IdTask { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? AdditionalData { get; set; }

    public long IdUser { get; set; }

    public byte IdTaskStatus { get; set; }

    public DateTime CreateDate { get; set; }

    public bool Active { get; set; }

    public virtual TaskStatus IdTaskStatusNavigation { get; set; } = null!;

    public virtual Users IdUserNavigation { get; set; } = null!;
}
