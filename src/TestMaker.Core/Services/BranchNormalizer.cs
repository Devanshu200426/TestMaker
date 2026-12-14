using System.Text.RegularExpressions;

namespace TestMaker.Core.Services;

/// <summary>
/// Turns the many ways students type their branch in a Google Form
/// ("Computer Science", "CSE", "B.Tech CS", "cse (ai&amp;ml)") into one short code.
/// Unknown branches are kept as typed (upper-cased) so nothing is lost.
/// </summary>
public static partial class BranchNormalizer
{
    // Key = branch text with everything except letters removed, upper-cased.
    private static readonly Dictionary<string, string> Map = new(StringComparer.Ordinal)
    {
        ["CSE"] = "CSE", ["CS"] = "CSE", ["COMPUTERSCIENCE"] = "CSE",
        ["COMPUTERSCIENCEENGINEERING"] = "CSE", ["COMPUTERSCIENCEANDENGINEERING"] = "CSE",
        ["COMPUTERENGINEERING"] = "CSE", ["CO"] = "CSE",

        ["IT"] = "IT", ["INFORMATIONTECHNOLOGY"] = "IT",

        ["CSEAIML"] = "CSE-AIML", ["AIML"] = "CSE-AIML", ["CSEAI"] = "CSE-AIML",
        ["ARTIFICIALINTELLIGENCEANDMACHINELEARNING"] = "CSE-AIML",
        ["ARTIFICIALINTELLIGENCEMACHINELEARNING"] = "CSE-AIML",
        ["CSEARTIFICIALINTELLIGENCEANDMACHINELEARNING"] = "CSE-AIML",

        ["CSEDS"] = "CSE-DS", ["DS"] = "CSE-DS", ["DATASCIENCE"] = "CSE-DS", ["CSEDATASCIENCE"] = "CSE-DS",
        ["AIDS"] = "AI-DS", ["ARTIFICIALINTELLIGENCEANDDATASCIENCE"] = "AI-DS",

        ["CSECS"] = "CSE-CY", ["CSECY"] = "CSE-CY", ["CYBERSECURITY"] = "CSE-CY", ["CSECYBERSECURITY"] = "CSE-CY",

        ["ECE"] = "ECE", ["EC"] = "ECE", ["ELECTRONICSANDCOMMUNICATION"] = "ECE",
        ["ELECTRONICSANDCOMMUNICATIONENGINEERING"] = "ECE", ["ELECTRONICSCOMMUNICATIONENGINEERING"] = "ECE",
        ["ELECTRONICSCOMMUNICATION"] = "ECE",

        ["EE"] = "EE", ["ELECTRICAL"] = "EE", ["ELECTRICALENGINEERING"] = "EE",
        ["EEE"] = "EEE", ["ELECTRICALANDELECTRONICS"] = "EEE", ["ELECTRICALANDELECTRONICSENGINEERING"] = "EEE",
        ["EN"] = "EN", ["ELECTRICALANDELECTRONICSEN"] = "EN",

        ["ME"] = "ME", ["MECH"] = "ME", ["MECHANICAL"] = "ME", ["MECHANICALENGINEERING"] = "ME",
        ["CE"] = "CE", ["CIVIL"] = "CE", ["CIVILENGINEERING"] = "CE",

        ["MCA"] = "MCA", ["MBA"] = "MBA", ["BCA"] = "BCA",
    };

    [GeneratedRegex("[^A-Z]")]
    private static partial Regex NonLetters();

    public static string Normalize(string? branch)
    {
        if (string.IsNullOrWhiteSpace(branch)) return "";
        string key = NonLetters().Replace(branch.ToUpperInvariant(), "");

        // Drop degree prefixes such as "BTech CSE" or "B.E. Mechanical"
        foreach (var prefix in new[] { "BTECH", "BE", "MTECH" })
        {
            if (key.StartsWith(prefix, StringComparison.Ordinal) && Map.ContainsKey(key[prefix.Length..]))
            {
                key = key[prefix.Length..];
                break;
            }
        }

        if (Map.TryGetValue(key, out var code)) return code;
        return branch.Trim().ToUpperInvariant();
    }
}
