using System;
using System.Collections.Generic;

namespace AuthenticationAndAuthorisation.Models;

public partial class FileModel
{
    public int Id { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public string? UploadedBy { get; set; }

    public DateTime? UploadedOn { get; set; }
}
