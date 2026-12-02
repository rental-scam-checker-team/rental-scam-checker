namespace RSC.Classes;

/// <summary>
/// The result of checking a listing's photo against the list of photos known to be reused in scams.
/// </summary>
public class PhotoCheckResult
{
    public bool IsReused { get; set; }
    public int SuggestedScore { get; set; }
    public string Flag { get; set; } = "";
}

/// <summary>
/// Photo reuse check (RSC-33 / REQ-21): scammers often reuse the same photos across many fake adverts.
/// Owner: Guru Prasad Kandel. Part of the Risk checks component.
/// This version compares the photo reference (a URL or an image hash) with a stored list of photos
/// that have been reported as reused. A production version would create a hash of the actual image
/// (a "perceptual hash") and compare it against the photos of every listing in the database.
/// </summary>
public static class PhotoCheck
{
    /// <summary>
    /// Photos (URLs or hashes) reported as reused in scam adverts. Stored in lower case so the
    /// match ignores capitals. In a real system this list would come from a database table.
    /// </summary>
    public static readonly HashSet<string> KnownReusedPhotos = new(StringComparer.OrdinalIgnoreCase)
    {
        "https://images.example.com/flat-reused-1.jpg",
        "https://images.example.com/flat-reused-2.jpg",
        "a1b2c3d4e5f6",
        "ffe04488aa11",
        "deadbeef1234",
    };

    public const int ReusedScore = 85;
    public const int CleanScore = 10;

    /// <summary>
    /// Checks one photo reference against the known-reused list. Case and spacing are ignored.
    /// </summary>
    public static PhotoCheckResult Check(string? photoReference)
    {
        var result = new PhotoCheckResult();

        if (string.IsNullOrWhiteSpace(photoReference))
        {
            result.SuggestedScore = CleanScore;
            result.Flag = "No photo to check";
            return result;
        }

        string trimmed = photoReference.Trim();

        if (KnownReusedPhotos.Contains(trimmed))
        {
            result.IsReused = true;
            result.SuggestedScore = ReusedScore;
            result.Flag = "Photo reported as reused in other scam adverts";
        }
        else
        {
            result.IsReused = false;
            result.SuggestedScore = CleanScore;
            result.Flag = "Photo not found in the reused-photo list (only known photos are checked)";
        }

        return result;
    }
}
