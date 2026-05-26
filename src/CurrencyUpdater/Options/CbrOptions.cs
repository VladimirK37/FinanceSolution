namespace CurrencyUpdater.Options;

/// <summary>
/// Strongly-typed options bound from the <c>Cbr</c> configuration section.
/// </summary>
public class CbrOptions
{
    /// <summary>Configuration section name.</summary>
    public const string SectionName = "Cbr";

    /// <summary>HTTP endpoint of the CBR daily XML feed.</summary>
    public string Url { get; set; } = "http://www.cbr.ru/scripts/XML_daily.asp";

    /// <summary>Polling interval in minutes.</summary>
    public int IntervalMinutes { get; set; } = 60;
}
