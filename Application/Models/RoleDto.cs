using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models;

public sealed record RoleDto(
    int Id,
    string Libelle,
    string[] Permissions
    );
