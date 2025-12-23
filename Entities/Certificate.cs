using System;
using System.Collections.Generic;

namespace IDS_main.Entities;

public partial class Certificate
{
    public int Id { get; set; }

    public int CourseId { get; set; }

    public int UserId { get; set; }

    public string VerificationCode { get; set; } = null!;

    public string? DownloadUrl { get; set; }

    public DateTime? GeneratedAt { get; set; }

    public virtual Course Course { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
