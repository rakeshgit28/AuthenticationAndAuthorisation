using System;
using System.Collections.Generic;

namespace AuthenticationAndAuthorisation.Models;

public partial class File
{
    public int Id { get; set; }

    public string Filename { get; set; } = null!;

    public string? FilePath { get; set; }

    public string? UploadedBy { get; set; }

    public DateTime? UploadedOn { get; set; }
}
