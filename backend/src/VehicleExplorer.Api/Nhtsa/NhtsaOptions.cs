using System.ComponentModel.DataAnnotations;

namespace VehicleExplorer.Api.Nhtsa;

public sealed class NhtsaOptions
{
    public const string SectionName = "Nhtsa";

    // The trailing slash matters: without it, HttpClient drops the last part of the path ("vehicles").
    [Required]
    [RegularExpression("^https?://.+/$", ErrorMessage = "Nhtsa:BaseUrl must be an absolute URL that ends with '/'.")]
    public string BaseUrl { get; init; } = "";
}