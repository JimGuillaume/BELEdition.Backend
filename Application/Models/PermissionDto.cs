using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models;

public sealed record PermissionDto(
    string Code, 
    string? Description
    );
