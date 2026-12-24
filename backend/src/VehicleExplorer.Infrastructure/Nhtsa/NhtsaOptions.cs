using System.ComponentModel.DataAnnotations;

namespace VehicleExplorer.Infrastructure.Nhtsa;

public sealed class NhtsaOptions
{
    public const string SectionName = "Nhtsa";

    [Required]
    [RegularExpression("^https?://.+/$", ErrorMessage = "Nhtsa:BaseUrl must be an absolute URL that ends with '/'.")]
    public string BaseUrl { get; init; } = "";
}