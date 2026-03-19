using System;
using System.Collections.Generic;

namespace Fu_School.Models;

public partial class News
{
    public int NewsId { get; set; }

    public string Title { get; set; } = null!;

    public string? Content { get; set; }

    public string? ImageUrl { get; set; }

    public DateTime? PublishDate { get; set; }
}
