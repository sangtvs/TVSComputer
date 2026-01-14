using System;
using WebElectrics.Domain.Common;

namespace WebElectrics.Domain.Entities;

public class ReviewImage : AuditableEntity
{
    public Guid ReviewImageId { get; set; }
    public Guid ReviewId { get; set; }
    public string ImagePath { get; set; } = string.Empty;
    public string? Caption { get; set; }

    public Review? Review { get; set; }
}

