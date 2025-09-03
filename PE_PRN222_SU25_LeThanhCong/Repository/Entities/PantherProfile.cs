using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Repository.Entities;

public partial class PantherProfile
{
    public int PantherProfileId { get; set; }
    public int PantherTypeId { get; set; }

    public string PantherName { get; set; } = null!;

    public decimal? Weight { get; set; }

    public string? Characteristics { get; set; }

    public string? Warning { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public virtual PantherType PantherType { get; set; } = null!;
}
