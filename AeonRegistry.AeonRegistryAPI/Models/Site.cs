using System;

namespace AeonRegistry.AeonRegistryAPI.Models;

public class Site
{
    public int Id { get; set; }
    [Required, MaxLength(200)]
    public string? Name { get; set; }
    [Required, MaxLength(200)]
    public string? Location { get; set; }
    [Required, MaxLength(200)]
    public string? Coordinates { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    [MaxLength(200)]
    public string? Description { get; set; }
    [MaxLength(2000)]
    public string? PublicNarrative { get; set; }
    [MaxLength(2000)]
    public string? AeonNarrative { get; set; }    
}
