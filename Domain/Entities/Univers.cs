using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Univers : AuditableEntity
{
    public required string IdAuteur { get; set; }

    public required string Nom { get; set; }

    public string? DescriptionSuccincte { get; set; }

    public string? DescriptionDetaillee { get; set; }
}
