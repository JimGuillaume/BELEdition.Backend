using Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Fiche : AuditableEntity
{
    public required string IdAuteur { get; set; }

    // Une des valeurs de TypesFiche ; ne change pas après la création
    public required string TypeFiche { get; set; }

    public required string Nom { get; set; }

    public string? DescriptionSuccincte { get; set; }

    public string? DescriptionDetaillee { get; set; }

    // OBJET
    public string? Usage { get; set; }

    // LIEU
    public string? MoyenAcces { get; set; }

    // EVENEMENT
    public string? Temporalite { get; set; }

    public string? Cause { get; set; }

    public string? Effets { get; set; }
}
