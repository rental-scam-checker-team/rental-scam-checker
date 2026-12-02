namespace RSC.Api.Models;

/// <summary>
/// What the React form sends to the photo check (RSC-33): the photo URL or image hash to check.
/// </summary>
public class PhotoCheckInput
{
    public string? PhotoReference { get; set; }
}
