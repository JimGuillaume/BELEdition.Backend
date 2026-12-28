using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public static class TypesFiche
{
    public const string Personnage = "PERSONNAGE";
    public const string Objet = "OBJET";
    public const string Lieu = "LIEU";
    public const string Evenement = "EVENEMENT";

    public static readonly string[] Tous = [Personnage, Objet, Lieu, Evenement];
}
