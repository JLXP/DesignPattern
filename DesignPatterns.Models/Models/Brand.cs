using System;
using System.Collections.Generic;

namespace DesignPatterns.Models.Models;

public partial class Brand
{
    public string Name { get; set; } = null!;

    public Guid BrandId { get; set; }
}
