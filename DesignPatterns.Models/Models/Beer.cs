using System;
using System.Collections.Generic;

namespace DesignPatterns.Models.Models;

public partial class Beer
{
    public string Name { get; set; } = null!;

    public string Style { get; set; } = null!;

    public int BeerId { get; set; }

    public Guid BrandId { get; set; }
}
