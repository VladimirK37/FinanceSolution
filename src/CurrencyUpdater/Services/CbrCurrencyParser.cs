using System.Globalization;
using System.Xml.Linq;

namespace CurrencyUpdater.Services;

/// <summary>
/// Parses the XML payload returned by <c>http://www.cbr.ru/scripts/XML_daily.asp</c>
/// into a list of <c>(CharCode, RatePerUnit)</c> tuples.
/// </summary>
public static class CbrCurrencyParser
{
    /// <summary>Parses CBR XML and returns currency code/rate pairs.</summary>
    public static IReadOnlyList<(string Name, decimal Rate)> Parse(string xml)
    {
        var document = XDocument.Parse(xml);
        var currencies = new List<(string Name, decimal Rate)>();

        foreach (var valute in document.Descendants("Valute"))
        {
            var charCode = valute.Element("CharCode")?.Value;
            var nominalText = valute.Element("Nominal")?.Value;
            var valueText = valute.Element("Value")?.Value?.Replace(',', '.');

            if (string.IsNullOrWhiteSpace(charCode) ||
                !int.TryParse(nominalText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var nominal) ||
                !decimal.TryParse(valueText, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ||
                nominal <= 0)
            {
                continue;
            }

            var ratePerUnit = value / nominal;
            currencies.Add((charCode, ratePerUnit));
        }

        return currencies;
    }
}
