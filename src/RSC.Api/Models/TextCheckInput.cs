namespace RSC.Api.Models;

/// <summary>
/// What the React form sends to the text check (RSC-32): the advert text to scan.
/// </summary>
public class TextCheckInput
{
    public string? Text { get; set; }
}
