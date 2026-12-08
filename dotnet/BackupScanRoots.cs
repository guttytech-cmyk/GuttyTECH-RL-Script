namespace GuttyRL;

/// <summary>
/// Pastas onde backups de .save podem existir, inclusive após migração v25.0.31 parcial.
/// </summary>
internal static class BackupScanRoots
{
    public const string DeprecatedPre2531 = "Deprecated_Pre25_0_31";

    public static IEnumerable<string> Enumerate(string backupDir)
    {
        string presets = Path.Combine(backupDir, "Presets");
        yield return Path.Combine(presets, "Best");
        yield return Path.Combine(backupDir, "SaveDataEpic");
        yield return presets;

        string quarantine = Path.Combine(backupDir, "Quarantine");
        if (Directory.Exists(quarantine))
            yield return quarantine;

        string deprecated = Path.Combine(backupDir, DeprecatedPre2531);
        if (!Directory.Exists(deprecated))
            yield break;

        string depPresets = Path.Combine(deprecated, "Presets");
        if (Directory.Exists(depPresets))
            yield return depPresets;

        string depEpic = Path.Combine(deprecated, "SaveDataEpic");
        if (Directory.Exists(depEpic))
            yield return depEpic;
    }
}