#nullable disable
using System;
using System.Text.RegularExpressions;
using Quire.Mirror;

namespace Quire.Controls.Help;

public static partial class EngNoteContextData
{
    [MirrorVerified("PtcControlsHelpEngNoteContextDataMechanicalDifferentialTests")]
    public static string HelpEnvVarName { get; private set; }

    private const string HelpEnvVarNameKey = "HelpEnvVarName";

    [global::Quire.Mirror.MirrorStub]
    [global::Quire.Mirror.MirrorBlocked("Measured with the gate: [GeneratedRegex] (shape 1) fails 11 rows: the nested <RegexGenerator_g>...KeyValuePairRegex_0 and its RunnerFactory/Runner types have no Mathcad counterpart, and the body ldsfld targets the Quire nested Instance field (Mathcad reads Ptc.Controls); the GeneratedCode attribute version also differs (compiler build)")]
    private static Regex KeyValuePairRegex() => throw global::Quire.Mirror.MirrorStub.NotImplemented();

    public static void Parse(string[] contextData)
    {
        if (contextData == null || contextData.Length == 0)
        {
            return;
        }
        foreach (string text in contextData)
        {
            if (!string.IsNullOrEmpty(text))
            {
                foreach (Match match in KeyValuePairRegex().Matches(text))
                {
                    string key = match.Groups["key"].Value;
                    string value = match.Groups["value"].Value;
                    if (string.Equals(key, HelpEnvVarNameKey, StringComparison.OrdinalIgnoreCase))
                    {
                        HelpEnvVarName = value;
                    }
                }
            }
        }
    }
}
